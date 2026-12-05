using Selenium.OOP.Tests.Utils;

namespace Selenium.OOP.Tests.Pages;

public sealed class LoginPage : BasePage
{
    private static readonly By UsernameInput = By.Id("userName");
    private static readonly By PasswordInput = By.Id("password");
    private static readonly By LoginButton = By.Id("login");
    private static readonly By ProfileUsername = By.Id("userName-value");
    private static readonly By LoginError = By.Id("name");

    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public string GetProfileUsername()
    {
        return WaitForVisible(ProfileUsername).Text;
    }

    public void SubmitCredentials(string username, string password)
    {
        Open(TestConfig.LoginUrl);
        WaitForVisible(UsernameInput).SendKeys(username);
        WaitForVisible(PasswordInput).SendKeys(password);
        WaitForClickable(LoginButton).Click();

        new WebDriverWait(Driver, TestConfig.NavigationTimeout).Until(driver =>
            driver.Url.Contains("/profile", StringComparison.Ordinal) ||
            driver.FindElements(LoginError).Any(element => element.Displayed));
    }

    public string GetErrorMessage()
    {
        return WaitForVisible(LoginError).Text;
    }
}
