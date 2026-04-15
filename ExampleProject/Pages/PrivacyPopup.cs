using OpenQA.Selenium;
using System.Linq;

namespace TimeAndDateAutomation.Pages
{
    public class PrivacyPopup : BasePage
    {
        private By popupHost = By.Id("usercentrics-cmp-ui");
        private By acceptButton = By.CssSelector("#accept");

        public PrivacyPopup(IWebDriver driver) : base(driver) { }

        public void CloseIfPresent()
        {
            var hosts = driver.FindElements(popupHost);

            if (!hosts.Any())
                return;

            IWebElement shadowHost = hosts.First();
            ISearchContext shadowRoot = shadowHost.GetShadowRoot();
            IWebElement targetButton = shadowRoot.FindElement(acceptButton);

            targetButton.Click();
        }
    }
}