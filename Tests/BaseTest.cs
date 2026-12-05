using Selenium.OOP.Tests.TestData;
using Selenium.OOP.Tests.Utils;

namespace Selenium.OOP.Tests.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    protected static void EnsureCredentialsConfigured()
    {
        if (!UserData.HasCredentials)
        {
            Assert.Ignore(
                "Fill ValidUsername and ValidPassword in UserData.cs to run this test.");
        }
    }

    [SetUp]
    public void SetUp()
    {
        Driver = DriverFactory.CreateChrome();
    }

    [TearDown]
    public void TearDown()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }
}
