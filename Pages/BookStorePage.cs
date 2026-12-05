using OpenQA.Selenium.Interactions;
using Selenium.OOP.Tests.Utils;

namespace Selenium.OOP.Tests.Pages;

public sealed class BookStorePage : BasePage
{
    private static readonly By SearchInput = By.Id("searchBox");
    private static readonly By BookTitleLinks = By.CssSelector("a[href^='/books?search=']");
    private static readonly By NoDataMessage = By.CssSelector(".rt-noData");
    private static readonly By AddToCollectionButton =
        By.XPath("//button[normalize-space(.)='Add To Your Collection']");

    public BookStorePage(IWebDriver driver) : base(driver)
    {
    }

    public void Open()
    {
        base.Open(TestConfig.BookStoreUrl);
        WaitForVisible(SearchInput, TestConfig.NavigationTimeout);
    }

    public IReadOnlyList<string> SearchBook(string keyword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyword);

        var previousTitles = GetBookTitles();
        var searchInput = WaitForVisible(SearchInput);
        searchInput.Clear();
        searchInput.SendKeys(keyword);

        Wait.Until(driver =>
        {
            var titles = driver.FindElements(BookTitleLinks)
                .Select(element => element.Text.Trim())
                .Where(title => title.Length > 0)
                .ToArray();

            var resultsChanged = !titles.SequenceEqual(previousTitles, StringComparer.Ordinal);
            var resultsMatch = titles.All(title =>
                title.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            return resultsChanged && (titles.Length == 0 || resultsMatch) ||
                   driver.FindElements(NoDataMessage).Any(element => element.Displayed);
        });

        return GetBookTitles();
    }

    private IReadOnlyList<string> GetBookTitles()
    {
        return Driver.FindElements(BookTitleLinks)
            .Select(element => element.Text.Trim())
            .Where(title => title.Length > 0)
            .ToArray();
    }

    public string? AddBookToCollection(string title)
    {
        var bookLink = By.XPath($"//a[normalize-space(.)={ToXPathLiteral(title)}]");
        WaitForClickable(bookLink).Click();
        var addButton = WaitForClickable(AddToCollectionButton, TestConfig.NavigationTimeout);
        new Actions(Driver).MoveToElement(addButton).Perform();
        addButton.Click();

        return AcceptAlert();
    }

    private static string ToXPathLiteral(string value)
    {
        if (!value.Contains('\''))
        {
            return $"'{value}'";
        }

        if (!value.Contains('"'))
        {
            return $"\"{value}\"";
        }

        var parts = value.Split('\'');
        return $"concat({string.Join(", \"'\", ", parts.Select(part => $"'{part}'"))})";
    }
}
