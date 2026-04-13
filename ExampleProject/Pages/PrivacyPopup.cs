using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System.Linq;

namespace TimeAndDateAutomation.Pages
{
    public class PrivacyPopup : BasePage
    {
        private By acceptButton = By.XPath("//button[contains(.,'Accept')]");

        public PrivacyPopup(IWebDriver driver) : base(driver, 5) { }

        public void CloseIfPresent()
        {
            try
            {
                var btn = driver.FindElements(acceptButton).FirstOrDefault();
                btn?.Click();
            }
            catch { }
        }
    }
}
