using OpenQA.Selenium.Chrome;

namespace Selenium.OOP.Tests.Utils;

public static class DriverFactory
{
    public static IWebDriver CreateChrome()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1280,1024");

        return new ChromeDriver(options);
    }
}
