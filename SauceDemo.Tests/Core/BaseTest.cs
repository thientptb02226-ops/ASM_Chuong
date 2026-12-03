using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SauceDemo.Tests.Config;

namespace SauceDemo.Tests.Core;

public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected TestSettings Settings => ConfigReader.Settings;

    [SetUp]
    public void BaseSetUp()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        Log($"[START] {testName} | Browser={Settings.Browser}, Headless={Settings.Headless}");
        Driver = CreateDriver(Settings);
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        var testName = TestContext.CurrentContext.Test.Name;

        try
        {
            if (outcome == TestStatus.Failed)
            {
                CaptureScreenshot(testName);
            }
            Log($"[END] {testName} | Result={outcome}");
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    protected static void Log(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss.fff}] [Thread-{Environment.CurrentManagedThreadId}] {message}";
        TestContext.Progress.WriteLine(line);
    }

    private void CaptureScreenshot(string testName)
    {
        try
        {
            if (Driver is not ITakesScreenshot screenshotDriver) return;

            var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults", "Screenshots");
            Directory.CreateDirectory(dir);

            var safeName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            var fullPath = Path.Combine(dir, fileName);

            screenshotDriver.GetScreenshot().SaveAsFile(fullPath);
            TestContext.AddTestAttachment(fullPath, $"Failure screenshot for {testName}");
            Log($"[SCREENSHOT] Saved to {fullPath}");
        }
        catch (Exception ex)
        {
            Log($"[WARN] Could not capture screenshot: {ex.Message}");
        }
    }

    private static IWebDriver CreateDriver(TestSettings settings)
    {
        return settings.Browser.ToLowerInvariant() switch
        {
            "firefox" => CreateFirefoxDriver(settings),
            "edge" => CreateEdgeDriver(settings),
            _ => CreateChromeDriver(settings)
        };
    }

    private static IWebDriver CreateChromeDriver(TestSettings settings)
    {
        var options = new ChromeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }
        options.AddArgument($"--window-size={settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        return new ChromeDriver(options);
    }

    private static IWebDriver CreateEdgeDriver(TestSettings settings)
    {
        var options = new EdgeOptions();
        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }
        options.AddArgument($"--window-size={settings.WindowSize}");
        return new EdgeDriver(options);
    }

    private static IWebDriver CreateFirefoxDriver(TestSettings settings)
    {
        var options = new FirefoxOptions();
        if (settings.Headless)
        {
            options.AddArgument("-headless");
        }
        return new FirefoxDriver(options);
    }
}
