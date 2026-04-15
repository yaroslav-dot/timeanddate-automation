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
            var privacyPopup = new PrivacyPopup(driver);
            privacyPopup.CloseIfPresent();

            var mainPage = new MainPage(driver);
            mainPage.ClickWeather();

            var weatherPage = new WeatherPage(driver);

            weatherPage.ClickSearchField();
            weatherPage.TypeCity("New York");
            weatherPage.ClickSearchResultByIndex(1);
            weatherPage.WaitForCityPage();

            Assert.That(weatherPage.IsCityPageOpenedForNewYork(), Is.True,
                "Страница погоды для New York не открылась.");

            Assert.That(weatherPage.IsTemperatureDisplayedInCelsius(), Is.True,
                "Изначально температура должна отображаться в Celsius.");

            weatherPage.OpenSettings();

            Assert.That(weatherPage.IsSettingsPopupDisplayed(), Is.True,
                "Popup Change Units for Weather не открылся.");

            weatherPage.ChangeTemperatureToFahrenheit();
            weatherPage.SaveSettings();

            Assert.That(weatherPage.IsTemperatureDisplayedInFahrenheit(), Is.True,
                "Температура должна отображаться в Fahrenheit.");
        }
    }
}