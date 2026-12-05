# Selenium OOP practice (C#)

This project automates the DemoQA Book Store using Selenium WebDriver, NUnit, and the Page Object Model.

## OOP design

The project applies OOP through the Page Object Model (POM). Its goal is to keep browser mechanics and page-specific behavior out of the test scenarios, rather than to demonstrate every OOP concept artificially.

| Principle | How it is used |
| --- | --- |
| **Abstraction** | `LoginPage`, `BookStorePage`, and `ProfilePage` expose page-level actions and state. Tests work with operations such as `SearchBook` and `DeleteBook` instead of locating and clicking Selenium elements themselves. |
| **Encapsulation** | Page locators and page-specific helper methods are private. `BasePage` provides protected driver and wait helpers to page subclasses, while public page methods form the supported interface for tests. |
| **Inheritance** | The three page objects derive from the abstract `BasePage` to reuse navigation and explicit-wait behavior. `BaseTest` similarly centralizes NUnit browser setup and teardown for test fixtures. |
| **Composition** | Tests create page objects that hold and use the same `IWebDriver`. A page object is composed around a browser session rather than owning browser creation or teardown. |
| **Constructor injection** | `IWebDriver` is passed to each page object's constructor. The tests currently wire dependencies manually; there is no dependency-injection container. `DriverFactory` separately creates the browser. |
| **Single responsibility** | Page objects perform UI actions and expose UI state or alert text. Tests arrange scenarios and contain NUnit assertions. `TestConfig` holds URLs and shared wait durations; `TestData` holds test inputs. |

### Concepts not currently used

There is no runtime polymorphism through page interfaces or overridden page behavior. The page classes are concrete and sealed, and `BasePage` has no virtual page operations. That is appropriate for the current small suite: add interfaces or interchangeable implementations only if tests need to run against multiple page implementations or browser strategies.

### OOP improvement opportunities

- Keep page methods focused on a single page-level action or query, and keep scenario assertions in tests.
- Continue sharing only genuinely common behavior in `BasePage`; avoid growing it into a general Selenium utility class.
- `UserData` currently combines a user record with static valid/invalid test credentials. If data sources or environments grow, separate the credential configuration from the user model and load secrets outside source control.
- Add browser/page interfaces only when there is a concrete need for substitutable implementations; inheritance and polymorphism are not goals by themselves.

## Requirements

- A DemoQA account for the login and delete-book tests. 
- Search tests do not require authentication.

## Run search tests

Run these commands from the project directory.

### PowerShell

```powershell
dotnet test .\Selenium.OOP.Tests.csproj --filter "FullyQualifiedName~SearchBookTests"
```

### Command Prompt (CMD)

```cmd
dotnet test .\Selenium.OOP.Tests.csproj --filter "FullyQualifiedName~SearchBookTests"
```

## Run the login tests

Configure `ValidUsername` and `ValidPassword` in `TestData/UserData.cs` for your local DemoQA account. Do not commit real credentials; use environment variables or a local secret store if these values are sensitive.

### PowerShell

```powershell
dotnet test .\Selenium.OOP.Tests.csproj --filter "FullyQualifiedName~LoginTests"
```

### Command Prompt (CMD)

```cmd
dotnet test .\Selenium.OOP.Tests.csproj --filter "FullyQualifiedName~LoginTests"
```

The login tests cover valid credentials, an invalid username, and an invalid password.

## Run the delete-book test

Use the same `ValidUsername` and `ValidPassword` values in `TestData/UserData.cs`. The current UI delete test requires only username and password.

### PowerShell

```powershell
dotnet test .\Selenium.OOP.Tests.csproj --filter "FullyQualifiedName~DeleteBookTests"
```

### Command Prompt (CMD)

```cmd
dotnet test .\Selenium.OOP.Tests.csproj --filter "FullyQualifiedName~DeleteBookTests"
```

Selenium Manager resolves the ChromeDriver automatically when the test starts.
