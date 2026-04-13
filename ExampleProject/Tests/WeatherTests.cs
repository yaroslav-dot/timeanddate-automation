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

            var main = new MainPage(driver);
            main.ClickWeather();

            var weather = new WeatherPage(driver);

            popup.CloseIfPresent(); // ← ВАЖНО: второй раз, popup появляется снова

            weather.ClickSearchField();
            weather.TypeCity("New York");
            weather.SelectNewYorkUSA();

            popup.CloseIfPresent(); // ← popup может появиться ТРЕТИЙ раз

            weather.WaitForCityPage();
            weather.OpenSettings();
            weather.ChangeTemperatureToFahrenheit();
            weather.SaveSettings();
        }

    }
}
