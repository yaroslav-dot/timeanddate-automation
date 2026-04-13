using OpenQA.Selenium;

namespace TimeAndDateAutomation.Pages
{
    public class MainPage : BasePage
    {
        private By weatherButton = By.XPath("//a[contains(@href,'/weather')]");

        public MainPage(IWebDriver driver) : base(driver) { }

        public void ClickWeather()
        {
            WaitAndFind(weatherButton).Click();
        }
    }
}
