using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace TestProject1.Pages // Убедитесь, что namespace соответствует названию вашего проекта (TestProject1)
{
    public class GoogleHomePage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        // 1. Приватные локаторы: Здесь храним, как найти элементы!
        private By SearchField = By.Name("q");

        // Конструктор - принимает драйвер при создании
        public GoogleHomePage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // Метод действия 1: Открыть страницу
        public void OpenPage()
        {
            driver.Navigate().GoToUrl("https://www.google.com/ncr");

            // Попробовать закрыть окно согласия, если оно есть
            try
            {
                var acceptButton = By.XPath("//button[.//div[contains(text(),'I agree') or contains(text(),'Согласен') or contains(text(),'Accept')]]");
                wait.Until(d => d.FindElements(acceptButton).Count > 0 && d.FindElement(acceptButton).Displayed);
                var btn = driver.FindElement(acceptButton);
                btn.Click();
            }
            catch { /* игнорировать, если нет */ }

            // Ждем появление поля поиска
            wait.Until(d => d.FindElements(SearchField).Count > 0 && d.FindElement(SearchField).Displayed);
        }

        // Метод действия 2: Ввести текст и нажать Enter
        public void SearchFor(string text)
        {
            var field = wait.Until(d => d.FindElement(SearchField));
            field.Clear();
            field.SendKeys(text + Keys.Enter);
        }

        // Добавьте сюда другие методы, например:
        // public bool IsSearchFieldVisible() { return driver.FindElement(SearchField).Displayed; }
    }
}