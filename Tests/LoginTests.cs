using Selenium.OOP.Tests.Pages;
using Selenium.OOP.Tests.TestData;

namespace Selenium.OOP.Tests.Tests;

[TestFixture]
public sealed class LoginTests : BaseTest
{
    [Test]
    public void Login_WithValidCredentials_ShowsProfile()
    {
        EnsureCredentialsConfigured();
        var loginPage = new LoginPage(Driver);

        loginPage.SubmitCredentials(UserData.Valid.Username, UserData.Valid.Password);

        Assert.That(Driver.Url, Does.Contain("/profile"));
        Assert.That(loginPage.GetProfileUsername(), Is.EqualTo(UserData.Valid.Username));
    }

    [Test]
    public void Login_WithInvalidUsername_ShowsError()
    {
        EnsureCredentialsConfigured();
        var loginPage = new LoginPage(Driver);
        var invalidCredentials = UserData.Invalid.Username;

        loginPage.SubmitCredentials(invalidCredentials.Username, invalidCredentials.Password);

        Assert.That(loginPage.GetErrorMessage(), Is.EqualTo(UserData.LoginFailureMessage));
        Assert.That(Driver.Url, Does.Not.Contain("/profile"));
    }

    [Test]
    public void Login_WithInvalidPassword_ShowsError()
    {
        EnsureCredentialsConfigured();
        var loginPage = new LoginPage(Driver);
        var invalidCredentials = UserData.Invalid.Password;

        loginPage.SubmitCredentials(invalidCredentials.Username, invalidCredentials.Password);

        Assert.That(loginPage.GetErrorMessage(), Is.EqualTo(UserData.LoginFailureMessage));
        Assert.That(Driver.Url, Does.Not.Contain("/profile"));
    }

    [Test]
    public void Login_WithInvalidUsernameAndPassword_ShowsError()
    {
        EnsureCredentialsConfigured();
        var loginPage = new LoginPage(Driver);
        var invalidCredentials = UserData.Invalid.UsernameAndPassword;

        loginPage.SubmitCredentials(invalidCredentials.Username, invalidCredentials.Password);

        Assert.That(loginPage.GetErrorMessage(), Is.EqualTo(UserData.LoginFailureMessage));
        Assert.That(Driver.Url, Does.Not.Contain("/profile"));
    }

}
