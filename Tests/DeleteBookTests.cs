using Selenium.OOP.Tests.Pages;
using Selenium.OOP.Tests.TestData;

namespace Selenium.OOP.Tests.Tests;

[TestFixture]
public sealed class DeleteBookTests : BaseTest
{
    [Test]
    public void DeleteBook_RemovesBookFromUserCollection()
    {
        EnsureCredentialsConfigured();

        var loginPage = new LoginPage(Driver);
        var bookStorePage = new BookStorePage(Driver);
        var profilePage = new ProfilePage(Driver);
        var userData = UserData.Valid;
        var initialStateKnown = false;
        var bookWasInitiallyPresent = false;

        try
        {
            loginPage.SubmitCredentials(userData.Username, userData.Password);

            profilePage.Open();
            bookWasInitiallyPresent = profilePage.IsBookDisplayed(BookData.Title);
            initialStateKnown = true;

            if (!bookWasInitiallyPresent)
            {
                AddBookToCollection(bookStorePage);
            }

            profilePage.Open();
            Assert.That(profilePage.IsBookDisplayed(BookData.Title), Is.True);

            var deleteMessage = profilePage.DeleteBook(BookData.Title);
            Assert.That(deleteMessage, Does.Contain("Book deleted"));

            profilePage.Open();
            Assert.That(profilePage.IsBookDisplayed(BookData.Title), Is.False);
        }
        finally
        {
            if (initialStateKnown)
            {
                RestoreInitialCollectionState(
                    bookWasInitiallyPresent,
                    profilePage,
                    bookStorePage);
            }
        }
    }

    private static void AddBookToCollection(BookStorePage bookStorePage)
    {
        bookStorePage.Open();
        var matchingBooks = bookStorePage.SearchBook(BookData.Title);
        Assert.That(matchingBooks, Does.Contain(BookData.Title));

        var addMessage = bookStorePage.AddBookToCollection(BookData.Title);
        Assert.That(addMessage, Does.Contain("Book added"));
    }

    private static void RestoreInitialCollectionState(
        bool bookWasInitiallyPresent,
        ProfilePage profilePage,
        BookStorePage bookStorePage)
    {
        profilePage.Open();
        var bookIsPresent = profilePage.IsBookDisplayed(BookData.Title);

        if (bookWasInitiallyPresent && !bookIsPresent)
        {
            AddBookToCollection(bookStorePage);
        }
        else if (!bookWasInitiallyPresent && bookIsPresent)
        {
            var deleteMessage = profilePage.DeleteBook(BookData.Title);
            Assert.That(deleteMessage, Does.Contain("Book deleted"));
        }
    }
}
