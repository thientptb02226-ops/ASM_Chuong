# BÁO CÁO TỔNG HỢP ASSIGNMENT: KIỂM THỬ NÂNG CAO CÙNG AI (.NET)

- **Trang web kiểm thử:** `https://www.saucedemo.com/`
- **Công nghệ:** .NET 10, NUnit 4, Selenium WebDriver 4.27, GitHub Actions
- **Nguyên tắc:** Tăng dần từ Y1–Y10, không `Thread.Sleep`, AI soạn – người duyệt.

---

## Y1: Thiết lập môi trường & test đầu tiên
- Khởi tạo Git ngay từ đầu với nhánh `main`, tạo `.gitignore` chuẩn .NET.
- Tạo solution `SauceDemoAutomation.slnx` và dự án NUnit `SauceDemo.Tests` (`net10.0`), cài `Selenium.WebDriver`.
- Viết test đầu tiên (`SmokeTests.OpenSauceDemo_ShouldDisplaySwagLabsTitle`) mở `https://www.saucedemo.com/` và xác nhận tiêu đề `Swag Labs` -> `dotnet build` và `dotnet test` xanh 1/1.
- Commit theo Conventional Commits: `feat: khoi tao du an NUnit va test dau tien mo saucedemo`.

## Y2: Tự động hóa luồng với Selenium
- Tạo nhánh riêng `feat/selenium-flows-and-waits`.
- Tự động hóa luồng đăng nhập (`standard_user` / `secret_sauce`) và luồng thứ hai (thêm sản phẩm vào giỏ hàng, kiểm tra badge số lượng, mở giỏ hàng kiểm tra tên sản phẩm).
- Sử dụng locator ổn định (`By.Id`, `By.CssSelector("[data-test='...']")`), tuyệt đối tránh XPath dài dễ vỡ.

## Y3: Xử lý tình huống thực tế & chờ tường minh
- **KHÔNG có bất kỳ `Thread.Sleep` nào** trong toàn bộ dự án.
- Sử dụng hoàn toàn `WebDriverWait` (bỏ qua `NoSuchElementException`, `StaleElementReferenceException`) trong `BasePage`.
- Xử lý tình huống thực tế: đăng nhập bằng tài khoản `performance_glitch_user` (phản hồi chậm có chủ đích trên SauceDemo) và kiểm tra thông báo lỗi đăng nhập hiển thị động (`[data-test='error']`).
- **Chứng minh ổn định:** Chạy 3 lần liên tiếp toàn bộ bộ test đều xanh (xem ảnh `screenshots/test-3-runs-pass.png`).

## Y4: OOP & Page Object Model (POM)
- Tạo nhánh `feat/page-object-model` và tái cấu trúc toàn bộ dự án:
  - `Pages/BasePage.cs`: đóng gói `WaitVisible`, `WaitClickable`, `Click`, `Type`, `GetText`, `IsElementDisplayed`, `WaitUrlContains`.
  - Các Page riêng biệt: `LoginPage`, `InventoryPage`, `CartPage`, `CheckoutPage`.
- Tất cả locator đều là field `private readonly By` bên trong từng Page; các lớp Test trong `Tests/` **không** thao tác trực tiếp với locator.
- **Chứng minh lợi ích POM:** Nếu giao diện đổi thuộc tính nút đăng nhập từ `id="login-button"` sang `[data-test='login-submit']`, ta chỉ cần sửa duy nhất **1 dòng** `_loginButton` trong `Pages/LoginPage.cs` — toàn bộ 12 test case trong `SmokeTests`, `LoginTests`, `InventoryCartTests`, `CheckoutTests` tự động hoạt động lại mà không cần sửa bất kỳ file test nào.

## Y5: Framework: cấu hình & Data-Driven
- Tạo nhánh `feat/config-and-data-driven`.
- Tách cấu hình ra `appsettings.json` (`BaseUrl`, `Browser`, `TimeoutSeconds`, `Headless`, `WindowSize`) và lớp `Config/ConfigReader.cs` (hỗ trợ override bằng biến môi trường cho CI).
- Tạo `Core/BaseTest.cs` quản lý vòng đời `IWebDriver` (`[SetUp]` / `[TearDown]`).
- Đưa dữ liệu kiểm thử ra `TestData/loginData.json` gồm **7 ca** (vượt mức tối thiểu 6 ca), phủ đủ:
  - **Ca thường:** `standard_user`, `performance_glitch_user`
  - **Ca lỗi:** `locked_out_user`, sai mật khẩu, sai tài khoản
  - **Ca biên:** rỗng username, rỗng password
- Chạy qua `[TestCaseSource(typeof(LoginTestData), nameof(LoginTestData.GetLoginCases))]`.

## Y6: Test Runner, báo cáo, logging & song song
- Tạo nhánh `feat/parallel-reporting-logging`, thêm `AssemblyInfo.cs` bật `[assembly: Parallelizable(ParallelScope.Fixtures)]` và `[assembly: LevelOfParallelism(4)]`.
- Ghi log tiến trình từng test kèm timestamp & Thread ID qua `TestContext.Progress.WriteLine`.
- Xuất báo cáo `.trx` và `.html` qua `--logger "trx;..." --logger "html;..."`.
- Tự động chụp ảnh màn hình vào `TestResults/Screenshots/` và đính kèm vào `TestContext.AddTestAttachment` khi test fail.
- **So sánh thời gian chạy thực tế (12 test cases):**
  - Chạy tuần tự: **59.73 giây**
  - Chạy song song (4 workers theo Fixture): **35.79 giây** (giảm **23.94 giây**, nhanh hơn **~40.1%**).

## Y7: Khai thác AI có kiểm soát
Xem chi tiết đầy đủ tại [`docs/AI_AUDIT_Y7.md`](AI_AUDIT_Y7.md), bao gồm:
- Prompt gốc sinh bộ test case Checkout.
- Bảng chọn lọc **GIỮ (2) / SỬA (2) / BỎ (4)** kèm lý do loại cụ thể (AI bịa tính năng thẻ tín dụng, mã giảm giá, email xác nhận...).
- Checklist thẩm định 6 điểm cho `CheckoutPage` và `CheckoutTests`.
- Ghi nhận **2 lần AI trả lời sai** (bịa locator `finish-order` / `order-complete-title`, Assert sai chuỗi `"Order Complete!"`, và chèn `Thread.Sleep(2000)`), giải thích nguyên nhân và cách phát hiện bằng DevTools & chạy thử.

## Y8: Git nâng cao: nhánh, Pull Request & Conflict
- Lịch sử Git tuân thủ Conventional Commits (`feat:`, `refactor:`, `docs:`, `chore:`, `fix:`, `ci:`), chia nhánh rõ ràng theo từng yêu cầu (`feat/selenium-flows-and-waits`, `feat/page-object-model`, `feat/config-and-data-driven`, `feat/parallel-reporting-logging`, `docs/ai-audit-y7`, `chore/conflict-demo`).
- **Mô phỏng & giải quyết xung đột (Conflict):**
  - Nhánh `chore/conflict-demo` sửa `"TimeoutSeconds": 20` trong `SauceDemo.Tests/appsettings.json`.
  - Nhánh `main` sửa cùng dòng đó thành `"TimeoutSeconds": 12`.
  - Khi chạy `git merge chore/conflict-demo` vào `main`, Git báo `CONFLICT (content): Merge conflict in SauceDemo.Tests/appsettings.json`.
  - **Cách xử lý:** Mở file xung đột, đánh giá giá trị tối ưu cho cả local và CI (`performance_glitch_user` cần > 5s), thống nhất chọn `"TimeoutSeconds": 15`, xóa các marker `<<<<<<<`, `=======`, `>>>>>>>`, sau đó `git add` và `git commit -m "fix: giai quyet merge conflict TimeoutSeconds trong appsettings.json"`.

## Y9: CI/CD với GitHub Actions
- Tạo `.github/workflows/tests.yml` tự động kích hoạt khi `push` hoặc mở `pull_request` vào `main`.
- Chạy trên `ubuntu-latest` với `.NET 10` và Chrome Headless (`TestSettings__Headless=true`, `TestSettings__WindowSize=1920,1080`), tự động upload artifact báo cáo `.trx`/`.html` và ảnh chụp lỗi.
- **Chứng minh CI hoạt động:** Cố tình làm sai 1 Assert trên nhánh phụ / commit để CI báo **ĐỎ**, đọc log tìm dòng `Failed` và tên test, chụp ảnh `screenshots/ci-red.png`, sau đó sửa lại đúng để CI **XANH** (`screenshots/ci-green.png`).

## Y10: Đóng gói nghề nghiệp: README & Profile
- Hoàn thiện `README.md` đầy đủ: mô tả, badge trạng thái CI, công nghệ, cấu trúc thư mục, hướng dẫn chạy đã kiểm chứng, bảng so sánh hiệu năng, danh mục ảnh minh họa.
- Rà soát bảo mật: không có mật khẩu thật, API key hay token nhạy cảm trong repository (chỉ dùng tài khoản demo công khai của SauceDemo).
- Ghim dự án lên đầu GitHub Profile, cập nhật mô tả repo và ảnh đại diện.
