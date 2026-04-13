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
            var main = new MainPage(driver);
            main.ClickWeather();

            var weather = new WeatherPage(driver);

            weather.ClickSearchField();
            weather.TypeCity("New York");
            weather.SelectNewYorkUSA();

            weather.OpenSettings();
            weather.ChangeTemperatureToFahrenheit();
            weather.SaveSettings();
        }
    }
}
