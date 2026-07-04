using OpenQA.Selenium;

namespace PageObjectLab;

// Page Object: прячет структуру страницы (локаторы) за понятными методами,
// чтобы тесты работали через бизнес-язык ("Login"), а не через сырые селекторы.
public class LoginPage
{
    private readonly IWebDriver driver;

    private By UsernameField => By.Id("username");
    private By PasswordField => By.Id("password");
    private By SubmitButton => By.CssSelector("button[type='submit']");
    private By FlashMessage => By.Id("flash");

    public LoginPage(IWebDriver driver)
    {
        this.driver = driver;
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
    }

    public void Login(string username, string password)
    {
        driver.FindElement(UsernameField).SendKeys(username);
        driver.FindElement(PasswordField).SendKeys(password);
        driver.FindElement(SubmitButton).Click();
    }

    public string GetFlashMessageText()
    {
        return driver.FindElement(FlashMessage).Text;
    }
}
