using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System.Linq;
using System.Threading;

namespace TimeAndDateAutomation.Pages
{
    public class WeatherPage : BasePage
    {
        // Поле поиска
        private By searchField = By.CssSelector("input.picker-city__input");

        // Выпадающий список
        private By resultsList = By.XPath("//ul/li");

        // ТВОЯ кнопка настроек
        private By settingsButton = By.CssSelector("button.tb-conf");

        // Селект температуры
        private By tempSelect = By.XPath("//select[contains(@id,'wt-unit-temp')]");

        // Кнопка Save
        private By saveButton = By.XPath("//button[contains(.,'Save')]");

        public WeatherPage(IWebDriver driver) : base(driver) { }

        public void ClickSearchField()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(searchField)).Click();
        }

        public void TypeCity(string city)
        {
            var field = wait.Until(ExpectedConditions.ElementIsVisible(searchField));
            field.Clear();
            field.SendKeys(city);
            Thread.Sleep(600); // даём списку появиться
        }

        public void SelectNewYorkUSA()
        {
            wait.Until(ExpectedConditions.ElementExists(resultsList));

            var items = driver.FindElements(resultsList)
                              .Where(x => x.Displayed)
                              .ToList();

            var target = items.FirstOrDefault(x =>
                x.Text.Contains("New York") &&
                x.Text.Contains("USA")
            );

            target?.Click();
        }

        public void OpenSettings()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(settingsButton)).Click();
        }

        public void ChangeTemperatureToFahrenheit()
        {
            var select = wait.Until(ExpectedConditions.ElementIsVisible(tempSelect));
            select.Click();

            var option = select.FindElements(By.TagName("option"))
                               .FirstOrDefault(o => o.Text.Contains("Fahrenheit"));

            option?.Click();
        }

        public void SaveSettings()
        {
            wait.Until(ExpectedConditions.ElementToBeClickable(saveButton)).Click();
        }
    }
}
