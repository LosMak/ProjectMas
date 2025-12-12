using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace TestProject1.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        // Локаторы для элементов страницы
        private By UsernameField = By.Id("username");
        private By PasswordField = By.Id("password");
        private By LoginButton = By.XPath("//button[@type='submit']");
        private By StatusMessage = By.Id("flash"); // Сообщение об успешном/неудачном входе

        // Конструктор
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Метод действия 1: Открыть страницу логина
        public void OpenPage()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
            wait.Until(d => d.FindElements(UsernameField).Count > 0 && d.FindElement(UsernameField).Displayed);
        }

        // Метод действия 2: Выполнить логин
        public void PerformLogin(string username, string password)
        {
            wait.Until(d => d.FindElement(UsernameField)).SendKeys(username);
            wait.Until(d => d.FindElement(PasswordField)).SendKeys(password);
            wait.Until(d => d.FindElement(LoginButton)).Click();
        }

        // Метод для проверки (возвращает текст сообщения)
        public string GetStatusMessageText()
        {
            return wait.Until(d => d.FindElement(StatusMessage)).Text;
        }
    }
}