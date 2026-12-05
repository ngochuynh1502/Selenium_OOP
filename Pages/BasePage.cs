using Selenium.OOP.Tests.Utils;

namespace Selenium.OOP.Tests.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TestConfig.DefaultWaitTimeout);
    }

    protected IWebElement WaitForVisible(By locator)
    {
        return WaitForVisible(locator, Wait);
    }

    protected IWebElement WaitForVisible(By locator, TimeSpan timeout)
    {
        return WaitForVisible(locator, new WebDriverWait(Driver, timeout));
    }

    private static IWebElement WaitForVisible(By locator, WebDriverWait wait)
    {
        return wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed ? element : null;
        })!;
    }

    protected IWebElement WaitForClickable(By locator)
    {
        return WaitForClickable(locator, Wait);
    }

    protected IWebElement WaitForClickable(By locator, TimeSpan timeout)
    {
        return WaitForClickable(locator, new WebDriverWait(Driver, timeout));
    }

    private static IWebElement WaitForClickable(By locator, WebDriverWait wait)
    {
        return wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed && element.Enabled ? element : null;
        })!;
    }

    protected string? AcceptAlert()
    {
        var alertWait = new WebDriverWait(Driver, TestConfig.AlertTimeout);
        alertWait.Until(driver =>
        {
            try
            {
                _ = driver.SwitchTo().Alert();
                return true;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        });

        var alert = Driver.SwitchTo().Alert();
        var message = alert.Text;
        alert.Accept();
        return message;
    }

    public void Open(string url)
    {
        Driver.Navigate().GoToUrl(url);
    }
}
