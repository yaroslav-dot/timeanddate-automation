using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Linq;
using System.Threading;

namespace TimeAndDateAutomation.Pages
{
    public class WeatherPage : BasePage
    {
        private By searchField = By.CssSelector("input.picker-city__input");
        private By resultsList = By.XPath("//ul[contains(@class,'asu')]/li");
        private By nowBlock = By.Id("qlook");

        private By settingsButton = By.Id("set-f");

        // popup
        private By popupTitle = By.XPath("//div[contains(@class,'modal') or contains(@class,'popup')]//h2[contains(.,'Change Units for Weather')]");
        private By tempSelect = By.Id("fut");
        private By saveButton = By.XPath("//button[contains(.,'Save')]");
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
            Thread.Sleep(500);
        }

        public void SelectNewYorkUSA()
        {
            var items = wait.Until(d => d.FindElements(resultsList));

            var target = items.First(x =>
                x.Text.Trim().StartsWith("New York") &&
                !x.Text.Contains("(state)"));

            target.Click();
        }

        public void WaitForCityPage()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(nowBlock));
        }

        public void OpenSettings()
        {
            WaitForCityPage();
            wait.Until(ExpectedConditions.ElementToBeClickable(settingsButton)).Click();

            wait.Until(d =>
                d.FindElements(tempSelect).Any() &&
                d.FindElement(tempSelect).Displayed);
        }

        public bool IsSettingsPopupDisplayed()
        {
            return driver.FindElements(tempSelect).Any(e => e.Displayed);
        }

        public void ChangeTemperatureToFahrenheit()
        {
            var dropdown = new SelectElement(Find(tempSelect));

            // сначала пробуем по visible text
            try
            {
                dropdown.SelectByText("°Fahrenheit");
            }
            catch (NoSuchElementException)
            {
                // запасной вариант — по value
                dropdown.SelectByValue("2");
            }
        }

        public void SaveSettings()
        {
            Find(saveButton).Click();

            wait.Until(d =>
            {
                var elements = d.FindElements(tempSelect);
                return elements.Count == 0 || elements.All(e => !e.Displayed);
            });
        }

        public bool IsTemperatureDisplayedInCelsius()
        {
            return driver.FindElement(nowBlock).Text.Contains("°C");
        }

        public bool IsTemperatureDisplayedInFahrenheit()
        {
            return driver.FindElement(nowBlock).Text.Contains("°F");
        }

        public bool IsCityPageOpenedForNewYork()
        {
            return driver.Url.Contains("/weather/usa/new-york", StringComparison.OrdinalIgnoreCase)
                || driver.PageSource.Contains("Weather in New York");
        }
    }
}