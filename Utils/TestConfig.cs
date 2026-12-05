namespace Selenium.OOP.Tests.Utils;

public static class TestConfig
{
    public const string BookStoreUrl = "https://demoqa.com/books";
    public const string LoginUrl = "https://demoqa.com/login";
    public const string ProfileUrl = "https://demoqa.com/profile";

    public static readonly TimeSpan DefaultWaitTimeout = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan NavigationTimeout = TimeSpan.FromSeconds(15);
    public static readonly TimeSpan AlertTimeout = TimeSpan.FromSeconds(10);
}
