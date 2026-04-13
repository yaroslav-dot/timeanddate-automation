using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System.Linq;
using System.Threading;

namespace TimeAndDateAutomation.Pages
{
    public class WeatherPage : BasePage
    {
        private By searchField = By.CssSelector("input.picker-city__input");
        private By resultsList = By.XPath("//ul[@class='asu']/li");
        private By cityHeader = By.XPath("//h1[contains(@id,'wt-loc')]");
        private By nowBlock = By.Id("qlook");

        
        private By settingsButton = By.Id("wt-settings");

        private By popupRoot = By.XPath("//div[contains(@class,'wt-units')]");
        private By tempSelect = By.XPath("//select[contains(@id,'wt-unit-temp')]");
        private By saveButton = By.XPath("//button[contains(.,'Save')]");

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

            var target = items
                .First(x => x.Text.Trim().StartsWith("New York")
                         && !x.Text.Contains("(state)"));

            target.Click();
        }

        public void WaitForCityPage()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(cityHeader));
            wait.Until(ExpectedConditions.ElementIsVisible(nowBlock));
        }

        public void OpenSettings()
        {
            Thread.Sleep(1000); // 1 сек
            wait.Until(ExpectedConditions.ElementToBeClickable(settingsButton)).Click();
        }

        public bool IsPopupDisplayed()
        {
            return driver.FindElements(popupRoot).Any();
        }

        public void ChangeTemperatureToFahrenheit()
        {
            if (!IsPopupDisplayed())
                return;

            var select = Find(tempSelect);
            select.Click();
            select.FindElements(By.TagName("option"))[1].Click();
        }

        public void SaveSettings()
        {
            if (!IsPopupDisplayed())
                return;

            Find(saveButton).Click();
        }
    }
}
