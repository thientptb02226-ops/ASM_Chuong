# Thẩm định AI có kiểm soát (Yêu cầu 7)

Nguyên tắc xuyên suốt: **AI soạn, người duyệt** — mọi test case, Page Object và locator do AI sinh ra đều phải được đối chiếu trên DOM thật của `https://www.saucedemo.com/` và chạy kiểm chứng.

---

## 1. Prompt sinh bộ Test Case cho tính năng Checkout

```text
Bạn là QA Automation Engineer. Hãy đề xuất 8 test case cho tính năng Checkout trên trang https://www.saucedemo.com/ (từ giỏ hàng -> nhập thông tin khách hàng -> xác nhận đơn hàng -> hoàn tất), bao gồm ca thường, ca biên và ca lỗi. Trình bày dạng bảng gồm: ID, Tên test case, Bước thực hiện, Kết quả mong đợi.
```

### Bảng chọn lọc GIỮ / BỎ / SỬA (Loại ≥ 3 ca kèm lý do)

| ID | Test case AI đề xuất | Quyết định | Lý do chọn lọc / Chỉnh sửa |
|---|---|---|---|
| TC01 | Checkout thành công với đầy đủ First Name, Last Name, Postal Code | **GIỮ** | Luồng nghiệp vụ cốt lõi (Happy Path), đã cài đặt thành `Checkout_WithValidCustomerInfo_ShouldCompleteOrder`. |
| TC02 | Checkout thiếu Postal Code -> báo lỗi `Error: Postal Code is required` | **GIỮ** | Ca lỗi phổ biến, xác minh validation của form bước 1 (`Checkout_WithMissingPostalCode_ShouldDisplayErrorMessage`). |
| TC03 | Checkout thiếu First Name -> báo lỗi `Error: First Name is required` | **SỬA** | Có giá trị nhưng trùng cấu trúc với TC02; gom vào nhóm Data-Driven mở rộng hoặc ưu tiên giữ 1 ca lỗi đại diện để bộ test gọn, tránh dư thừa. |
| TC04 | Thanh toán bằng thẻ tín dụng (Visa/MasterCard) hết hạn | **BỎ** | **AI bịa tính năng**: SauceDemo là trang demo không có form nhập thẻ tín dụng thật (chỉ hiển thị thông tin tĩnh `SauceCard #31337` ở bước 2). |
| TC05 | Áp dụng mã giảm giá (Coupon Code) `SALE50` khi thanh toán | **BỎ** | **AI bịa tính năng**: Trang Checkout của SauceDemo không có ô nhập mã giảm giá. |
| TC06 | Kiểm tra email xác nhận đơn hàng gửi về hộp thư người dùng | **BỎ** | **Ngoài phạm vi hệ thống**: SauceDemo không có bước nhập email và không gửi email thật. |
| TC07 | Kiểm tra giỏ hàng rỗng vẫn bấm được Checkout | **BỎ** | **Không có giá trị kiểm thử ổn định / trùng lặp**: Trên SauceDemo nút Checkout vẫn cho bấm khi giỏ rỗng (hành vi cố ý của trang demo), không phải bug cần chặn CI. |
| TC08 | Kiểm tra tổng tiền (Item total + Tax = Total) ở bước Overview | **SỬA** | Ý tưởng tốt, cần làm rõ công thức thuế cố định 8% trên SauceDemo nếu tự động hóa ở giai đoạn sau. |

> Tổng kết chọn lọc: **GIỮ 2**, **SỬA 2**, **BỎ 4** (đạt yêu cầu loại ≥ 3 ca).

---

## 2. Checklist thẩm định 6 điểm cho Page Object / Test Method do AI sinh

Áp dụng cho `Pages/CheckoutPage.cs` và `Tests/CheckoutTests.cs`:

| # | Tiêu chí thẩm định | Kết quả | Ghi chú kiểm tra |
|---|---|---|---|
| 1 | **Không dùng `Thread.Sleep`** | Đạt | Đã thay toàn bộ bằng `WebDriverWait` trong `BasePage` (`WaitVisible`, `WaitClickable`, `WaitUrlContains`). |
| 2 | **Đúng chuẩn Page Object Model (POM)** | Đạt | Mọi locator nằm ở field `private readonly By` trong `CheckoutPage.cs`; file `CheckoutTests.cs` không gọi `By.*` hay `Driver.FindElement`. |
| 3 | **Locator ổn định & khớp DOM thật** | Đạt | Đã mở DevTools trên `saucedemo.com` kiểm tra từng thuộc tính `[data-test='firstName']`, `[data-test='lastName']`, `[data-test='postalCode']`, `[data-test='continue']`, `[data-test='finish']`, `[data-test='complete-header']`. |
| 4 | **Không hardcode cấu hình (URL/timeout)** | Đạt | Lấy `Settings.BaseUrl` và `Settings.TimeoutSeconds` từ `ConfigReader` (`appsettings.json`). |
| 5 | **Assert đúng nghiệp vụ** | Đạt | Kiểm tra đúng thông điệp `"Thank you for your order!"` và `"Postal Code is required"`. |
| 6 | **An toàn khi chạy song song (`ParallelScope.Fixtures`)** | Đạt | Kế thừa `BaseTest`, mỗi Fixture có `IWebDriver` riêng biệt, không dùng biến `static` chia sẻ driver. |

---

## 3. Ghi nhận các lần AI trả lời SAI & cách phát hiện (Bắt buộc)

### Lần sai #1: AI bịa locator và Assert sai chuỗi thông báo hoàn tất
- **Đầu ra sai của AI:**
  ```csharp
  private readonly By _finishButton = By.Id("finish-order"); // SAI
  private readonly By _completeHeader = By.ClassName("order-complete-title"); // SAI
  // Trong test:
  Assert.That(checkoutPage.GetCompleteHeader(), Is.EqualTo("Order Complete!")); // SAI
  ```
- **Vì sao sai:**
  1. Trên DOM thật của `checkout-step-two.html`, nút hoàn tất có `id="finish"` và `data-test="finish"`, không có `finish-order`.
  2. Trên `checkout-complete.html`, thẻ tiêu đề là `<h2 class="complete-header" data-test="complete-header">Thank you for your order!</h2>`.
- **Cách phát hiện:**
  - Mở Chrome DevTools (Inspect Element) đối chiếu trực tiếp DOM thật trước khi commit.
  - Chạy `dotnet test` thấy lỗi `WebDriverTimeoutException` (không tìm thấy `finish-order`) và sau khi sửa locator thì Assert fail vì chuỗi thực tế là `"Thank you for your order!"`.
- **Cách sửa:** Đổi sang `By.CssSelector("[data-test='finish']")`, `By.CssSelector("[data-test='complete-header']")` và Assert `Is.EqualTo("Thank you for your order!")`.

### Lần sai #2: AI chèn `Thread.Sleep(2000)` để chờ chuyển trang
- **Đầu ra sai của AI:**
  ```csharp
  Click(_continueButton);
  Thread.Sleep(2000); // SAI — vi phạm nguyên tắc chờ tường minh
  Click(_finishButton);
  ```
- **Vì sao sai:**
  - `Thread.Sleep` làm chậm bộ test một cách cứng nhắc và dễ gây flaky test trên máy ảo CI nếu trang tải chậm hơn 2 giây.
  - Vi phạm nghiêm trọng tiêu chí Y3 của dự án (KHÔNG được còn `Thread.Sleep`).
- **Cách phát hiện:**
  - Rà soát code theo Checklist 6 điểm (mục #1) và chạy lệnh tìm kiếm `Select-String -Path SauceDemo.Tests -Pattern "Thread\.Sleep" -Recurse`.
- **Cách sửa:** Xóa `Thread.Sleep(2000)` và dùng `WaitUrlContains("checkout-step-two.html")` kết hợp `WaitClickable(_finishButton)` trong `BasePage`.
