using Microsoft.Extensions.Configuration;

namespace SauceDemo.Tests.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 15;
    public bool Headless { get; set; } = true;
    public string WindowSize { get; set; } = "1920,1080";
}

public static class ConfigReader
{
    private static readonly Lazy<TestSettings> _settings = new(() =>
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var settings = new TestSettings();
        config.GetSection("TestSettings").Bind(settings);
        return settings;
    });

    public static TestSettings Settings => _settings.Value;
}
