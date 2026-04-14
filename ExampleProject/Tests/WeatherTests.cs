using NUnit.Framework;
using OpenQA.Selenium;
using TimeAndDateAutomation.Drivers;
using TimeAndDateAutomation.Pages;

namespace TimeAndDateAutomation.Tests
{
    public class WeatherTests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new DriverFactory().CreateDriver();
            driver.Navigate().GoToUrl("https://www.timeanddate.com");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }

        [Test]
        public void ChangeTemperatureToFahrenheit()
        {
            var popup = new PrivacyPopup(driver);
            popup.CloseIfPresent();

            var mainPage = new MainPage(driver);
            mainPage.ClickWeather();

            var weatherPage = new WeatherPage(driver);

            weatherPage.ClickSearchField();
            weatherPage.TypeCity("New York");
            weatherPage.SelectNewYorkUSA();
            weatherPage.WaitForCityPage();

            Assert.That(weatherPage.IsCityPageOpenedForNewYork(), Is.True,
                "Страница города New York не открылась.");

            Assert.That(weatherPage.IsTemperatureDisplayedInCelsius(), Is.True,
                "Температура изначально должна отображаться в Celsius.");

            weatherPage.OpenSettings();

            Assert.That(weatherPage.IsSettingsPopupDisplayed(), Is.True,
                "Popup Change Units for Weather не открылся.");

            weatherPage.ChangeTemperatureToFahrenheit();
            weatherPage.SaveSettings();

            Assert.That(weatherPage.IsSettingsPopupDisplayed(), Is.False,
                "Popup Change Units for Weather не закрылся после сохранения.");

            Assert.That(weatherPage.IsTemperatureDisplayedInFahrenheit(), Is.True,
                "Температура должна отображаться в Fahrenheit.");
        }
    }
}