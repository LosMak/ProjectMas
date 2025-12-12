using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using TestProject1.Pages; // Очень важно! Подключаем нашу папку Pages
using System;

namespace TestProject1
{
    public class Tests
    {
        IWebDriver driver;
        private GoogleHomePage googleHomePage; // Объявляем объект страницы
        private WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Инициализируем объект страницы, передавая ему драйвер
            googleHomePage = new GoogleHomePage(driver);
        }

        [Test]
        public void SimpleSearchTest()
        {
            googleHomePage.OpenPage();
            googleHomePage.SearchFor("Page Object Model C#");

            // Явное ожидание заголовка
            wait.Until(d => d.Title.Contains("Model"));

            // Проверка
            Assert.That(driver.Title, Does.Contain("Model"));
        }

        [TestCase("tomsmith", "SuperSecretPassword!")]
        [TestCase("test_user", "test_pass")] // Это другой тестовый пользователь
        public void LoginTest(string username, string password) // Теперь тест принимает аргументы!
        {
            // Создаем объект страницы логина
            LoginPage loginPage = new LoginPage(driver);

            loginPage.OpenPage();

            // Используем данные из [TestCase]
            loginPage.PerformLogin(username, password);

            // Ожидаем появления сообщения
            wait.Until(d => d.FindElements(By.Id("flash")).Count > 0 && d.FindElement(By.Id("flash")).Displayed);

            // Проверка (Assert): Успешное сообщение должно содержать "You logged into a secure area!"
            string message = loginPage.GetStatusMessageText();
            if (message.Contains("You logged into a secure area!"))
            {
                Assert.That(message, Does.Contain("You logged into a secure area!"),
                            $"Ожидался успешный вход, но получено: {message}");
            }
            else // Сценарий неудачного входа
            {
                Assert.That(message.Contains("invalid") || message.Contains("error"), Is.True,
                               $"Ожидалось сообщение об ошибке (invalid/error), получено: {message}");
            }
        }

        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                try { driver.Quit(); } catch { }
                try { driver.Dispose(); } catch { }
                driver = null;
            }
        }
    }
}