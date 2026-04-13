using OpenQA.Selenium;
using System.Linq;

namespace TimeAndDateAutomation.Pages
{
    public class PrivacyPopup : BasePage
    {
        private By acceptButton = By.XPath("//button[contains(.,'Accept')]");

        public PrivacyPopup(IWebDriver driver) : base(driver) { }

        public void CloseIfPresent()
        {
            var btn = driver.FindElements(acceptButton).FirstOrDefault();
            btn?.Click();
        }
    }
}
