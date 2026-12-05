using Selenium.OOP.Tests.Pages;
using Selenium.OOP.Tests.TestData;

namespace Selenium.OOP.Tests.Tests;

[TestFixture]
public sealed class SearchBookTests : BaseTest
{
    [TestCaseSource(nameof(SearchKeywords))]
    public void SearchBook_ReturnsOnlyMatchingTitles(string keyword)
    {
        var bookStorePage = new BookStorePage(Driver);
        bookStorePage.Open();

        var titles = bookStorePage.SearchBook(keyword);
        var unmatchedTitles = titles
            .Where(title => !title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var passed = unmatchedTitles.Length == 0;

        TestContext.Progress.WriteLine(
            $"Keyword: \"{keyword}\" | Found: {(titles.Count > 0 ? "Yes" : "No")} | " +
            $"Results: {titles.Count} | Status: {(passed ? "PASSED" : "FAILED")}");

        Assert.That(unmatchedTitles, Is.Empty,
            $"Search results for \"{keyword}\" included titles that do not match.");
    }

    private static IEnumerable<string> SearchKeywords => SearchKeywordData.Keywords;
}
