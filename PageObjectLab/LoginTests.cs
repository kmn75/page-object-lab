using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace PageObjectLab;

public class LoginTests
{
    private IWebDriver driver;
    private LoginPage loginPage;

    [SetUp]
    public void Setup()
    {
        var options = new ChromeOptions();
        //options.AddArgument("--headless=new");
        driver = new ChromeDriver(options);
        loginPage = new LoginPage(driver);
    }

    [Test]
    public void Login_WithValidCredentials_ShowsSuccessMessage()
    {
        loginPage.Login("tomsmith", "SuperSecretPassword!");

        Assert.That(loginPage.GetFlashMessageText(), Does.Contain("You logged into a secure area"));
    }

    [Test]
    public void Login_WithInvalidCredentials_ShowsErrorMessage()
    {
        loginPage.Login("wronguser", "wrongpassword");

        Assert.That(loginPage.GetFlashMessageText(), Does.Contain("Your username is invalid"));
    }

    [TearDown]
    public void TearDown()
    {
        driver.Quit();
        driver.Dispose();
    }
}
