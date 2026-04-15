using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;

namespace TimeAndDateAutomation.Pages
{
    public class WeatherPage : BasePage
    {
        private By searchField = By.CssSelector("input.picker-city__input");
        private By resultsList = By.XPath("//ul[contains(@class,'asu')]/li");
        private By nowBlock = By.Id("qlook");

        private By settingsButton = By.Id("set-f");

        private By temperatureSelect = By.Id("fut");
        private By saveButton = By.XPath("//button[contains(.,'Save')]");
        private By cityTitle = By.XPath("//h1[contains(.,'Weather in')]");
        private By currentTemperature = By.XPath("//*[@id='qlook']//*[contains(text(),'°C') or contains(text(),'°F')]");

        public WeatherPage(IWebDriver driver) : base(driver) { }

        public void ClickSearchField()
        {
            Find(searchField).Click();
        }

        public void TypeCity(string city)
        {
            var field = Find(searchField);
            field.Clear();
            field.SendKeys(city);
        }

        public void ClickSearchResultByIndex(int index)
        {
            var items = wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(resultsList));
            items.ElementAt(index).Click();
        }

        public void WaitForCityPage()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(nowBlock));
        }

        public void OpenSettings()
        {
            Find(settingsButton).Click();
        }

        public bool IsSettingsPopupDisplayed()
        {
            try
            {
                return wait.Until(d =>
                {
                    var elements = d.FindElements(temperatureSelect);
                    return elements.Any() && elements.First().Displayed;
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public void ChangeTemperatureToFahrenheit()
        {
            var dropdown = new SelectElement(Find(temperatureSelect));
            dropdown.SelectByValue("2");
        }

        public void SaveSettings()
        {
            Find(saveButton).Click();
            wait.Until(d =>
            {
                var elements = d.FindElements(temperatureSelect);
                return !elements.Any() || elements.All(e => !e.Displayed);
            });
        }

        public bool IsTemperatureDisplayedInCelsius()
        {
            return Find(currentTemperature).Text.Contains("°C");
        }

        public bool IsTemperatureDisplayedInFahrenheit()
        {
            return Find(currentTemperature).Text.Contains("°F");
        }

        public bool IsCityPageOpenedForNewYork()
        {
            return Find(cityTitle).Text.Contains("New York", StringComparison.OrdinalIgnoreCase);
        }
    }
}