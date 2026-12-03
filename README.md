# SauceDemo Automation Framework (.NET + Selenium + NUnit)

[![.NET Selenium Automation Tests](https://github.com/thientptb02226-ops/saucedemo-automation-dotnet/actions/workflows/tests.yml/badge.svg)](https://github.com/thientptb02226-ops/saucedemo-automation-dotnet/actions/workflows/tests.yml)

Framework kiểm thử tự động End-to-End cho trang [SauceDemo](https://www.saucedemo.com/) được xây dựng theo kiến trúc **Page Object Model (POM)**, **Data-Driven (JSON)**, **chạy song song theo Fixture**, **chờ tường minh (`WebDriverWait`)**, tự động chụp ảnh màn hình khi test lỗi và tích hợp **CI/CD với GitHub Actions**.

---

## Công nghệ sử dụng

- **.NET 10.0** (C#)
- **NUnit 4** (`NUnit`, `NUnit3TestAdapter`)
- **Selenium WebDriver 4.27** (`Selenium.WebDriver`, `Selenium.Support`)
- **Microsoft.Extensions.Configuration** (đọc `appsettings.json` + biến môi trường)
- **GitHub Actions** (CI chạy Chrome Headless trên `ubuntu-latest`)

---

## Cấu trúc thư mục

```text
.
├── .github/
│   └── workflows/
│       └── tests.yml                  # Pipeline CI/CD chạy test tự động khi push/PR vào main
├── docs/
│   ├── AI_AUDIT_Y7.md                 # Báo cáo thẩm định AI (prompt, bảng GIỮ/BỎ/SỬA, bắt AI sai)
│   └── BAO_CAO_TONG_HOP.md            # Báo cáo tổng hợp 10 yêu cầu (Y1–Y10)
├── screenshots/                       # Ảnh minh chứng (3 lần chạy xanh, báo cáo, CI, PR, profile)
├── SauceDemo.Tests/
│   ├── Config/
│   │   └── ConfigReader.cs            # Đọc cấu hình từ appsettings.json & Environment Variables
│   ├── Core/
│   │   └── BaseTest.cs                # Khởi tạo/đóng WebDriver, logging, chụp ảnh khi fail
│   ├── Pages/
│   │   ├── BasePage.cs                # Hàm tương tác phần tử kèm WebDriverWait (KHÔNG Thread.Sleep)
│   │   ├── LoginPage.cs               # POM trang đăng nhập
│   │   ├── InventoryPage.cs           # POM trang danh sách sản phẩm
│   │   ├── CartPage.cs                # POM trang giỏ hàng
│   │   └── CheckoutPage.cs            # POM luồng thanh toán
│   ├── TestData/
│   │   ├── loginData.json             # 7 bộ dữ liệu đăng nhập (ca thường, ca biên, ca lỗi)
│   │   └── LoginTestData.cs           # Cung cấp TestCaseSource cho NUnit
│   ├── Tests/
│   │   ├── SmokeTests.cs              # Kiểm tra mở trang & tiêu đề
│   │   ├── LoginTests.cs              # Data-Driven tests đăng nhập
│   │   ├── InventoryCartTests.cs      # Thêm giỏ hàng & sắp xếp giá
│   │   └── CheckoutTests.cs           # Luồng Checkout & validation lỗi
│   ├── AssemblyInfo.cs                # Bật chạy song song ParallelScope.Fixtures
│   └── appsettings.json               # Cấu hình URL, Browser, Timeout, Headless, WindowSize
└── SauceDemoAutomation.slnx
```

---

## Hướng dẫn cài đặt và chạy test

### Yêu cầu môi trường
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Trình duyệt Google Chrome (Selenium 4 tự động tải ChromeDriver tương thích qua Selenium Manager)

### Các lệnh chạy

```bash
# 1. Clone dự án
git clone https://github.com/thientptb02226-ops/saucedemo-automation-dotnet.git
cd saucedemo-automation-dotnet

# 2. Restore và Build
dotnet restore
dotnet build

# 3. Chạy toàn bộ test (song song theo Fixture) và xuất báo cáo .trx + .html
dotnet test --logger "trx;LogFileName=test_results.trx" --logger "html;LogFileName=test_report.html"
```

### Chạy với giao diện trình duyệt (tắt Headless)

```powershell
# PowerShell (Windows)
$env:TestSettings__Headless="false"
dotnet test
```

```bash
# Bash (Linux/macOS)
TestSettings__Headless=false dotnet test
```

---

## Hiệu năng: Tuần tự vs Song song (12 test cases)

| Chế độ chạy | Cấu hình | Kết quả | Thời gian |
|---|---|---|---|
| Tuần tự | Không bật `Parallelizable` | 12/12 Passed | **59.73 giây** |
| Song song | `ParallelScope.Fixtures`, `LevelOfParallelism(4)` | 12/12 Passed | **35.79 giây** (~40% nhanh hơn) |

---

## Ảnh minh họa (Screenshots)

*(Cập nhật các ảnh chụp màn hình vào thư mục `screenshots/` sau khi push lên GitHub)*

- `screenshots/test-3-runs-pass.png` — Chạy 3 lần liên tiếp đều xanh
- `screenshots/test-report.png` — Báo cáo `.trx` / `.html`
- `screenshots/ci-red.png` — Minh chứng CI báo đỏ khi cố tình làm sai 1 test
- `screenshots/ci-green.png` — CI xanh sau khi sửa lỗi
- `screenshots/pull-request.png` — Pull Request đã được merge vào `main`
- `screenshots/github-profile.png` — GitHub Profile đã ghim dự án
