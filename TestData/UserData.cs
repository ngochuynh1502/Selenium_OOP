namespace Selenium.OOP.Tests.TestData;

public sealed record UserData(string Username, string Password, string? UserId)
{
    public const string LoginFailureMessage = "Invalid username or password!";

    public const string ValidUsername = "ngoctest";
    public const string ValidPassword = "!Ngoctest123";
    public const string InvalidUsername = "INVALID_DEMOQA_USERNAME";
    public const string InvalidPassword = "INVALID_DEMOQA_PASSWORD";

    public static UserData Valid => new(ValidUsername, ValidPassword, null);

    public static bool HasCredentials =>
        !string.IsNullOrWhiteSpace(ValidUsername) &&
        !string.IsNullOrWhiteSpace(ValidPassword) &&
        ValidUsername != "YOUR_DEMOQA_USERNAME" &&
        ValidPassword != "YOUR_DEMOQA_PASSWORD";

    public static class Invalid
    {
        public static UserData Username => new(InvalidUsername, ValidPassword, null);
        public static UserData Password => new(ValidUsername, InvalidPassword, null);
        public static UserData UsernameAndPassword => new(InvalidUsername, InvalidPassword, null);
    }
}