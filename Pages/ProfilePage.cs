using Selenium.OOP.Tests.Utils;

namespace Selenium.OOP.Tests.Pages;

public sealed class ProfilePage : BasePage
{
    private static readonly By SearchInput = By.Id("searchBox");
    private static readonly By BookTable = By.TagName("table");
    private static readonly By BookRows = By.CssSelector("table tbody tr");
    private static readonly By DeleteIcon = By.CssSelector("span[title='Delete']");
    private static readonly By DeleteConfirmationButton = By.Id("closeSmallModal-ok");

    public ProfilePage(IWebDriver driver) : base(driver)
    {
    }

    public void Open()
    {
        base.Open(TestConfig.ProfileUrl);
        WaitForVisible(SearchInput);
        WaitForVisible(BookTable);
    }

    public bool IsBookDisplayed(string title)
    {
        SearchForBook(title);
        return TryWaitForBookRow(title, out _);
    }

    public string? DeleteBook(string title)
    {
        SearchForBook(title);
        _ = WaitForBookRow(title);
        WaitForClickable(DeleteIcon).Click();
        WaitForClickable(DeleteConfirmationButton).Click();
        return AcceptAlert();
    }

    private void SearchForBook(string title)
    {
        WaitForVisible(BookTable);
        var searchInput = WaitForVisible(SearchInput);
        searchInput.Clear();
        searchInput.SendKeys(title);
    }

    private bool TryWaitForBookRow(string title, out IWebElement? row)
    {
        try
        {
            row = WaitForBookRow(title);
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            row = null;
            return false;
        }
    }

    private IWebElement WaitForBookRow(string title)
    {
        return Wait.Until(driver =>
        {
            var row = FindBookRow(title);
            if (row is null)
            {
                return null;
            }

            var visibleTitles = GetBookTitles();
            return visibleTitles.Count > 0 &&
                   visibleTitles.All(bookTitle =>
                       string.Equals(bookTitle, title, StringComparison.Ordinal))
                ? row
                : null;
        })!;
    }

    private IReadOnlyList<string> GetBookTitles()
    {
        return Driver.FindElements(BookRows)
            .SelectMany(row => row.FindElements(By.CssSelector("a")))
            .Select(link => link.Text.Trim())
            .Where(bookTitle => bookTitle.Length > 0)
            .ToArray();
    }

    private IWebElement? FindBookRow(string title)
    {
        return Driver.FindElements(BookRows)
            .FirstOrDefault(row =>
                row.FindElements(By.CssSelector("a"))
                    .Any(link => string.Equals(link.Text.Trim(), title, StringComparison.Ordinal)));
    }
}
