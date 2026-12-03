using System.Text.Json;
using NUnit.Framework;

namespace SauceDemo.Tests.TestData;

public class LoginCase
{
    public string CaseName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool ExpectSuccess { get; set; }
    public string ExpectedError { get; set; } = string.Empty;
}

public static class LoginTestData
{
    public static IEnumerable<TestCaseData> GetLoginCases()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "loginData.json");
        var json = File.ReadAllText(path);
        var cases = JsonSerializer.Deserialize<List<LoginCase>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];

        foreach (var item in cases)
        {
            yield return new TestCaseData(item).SetName(item.CaseName);
        }
    }
}
