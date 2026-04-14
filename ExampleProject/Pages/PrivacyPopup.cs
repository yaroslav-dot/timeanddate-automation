using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace TimeAndDateAutomation.Pages
{
    public class PrivacyPopup : BasePage
    {
        private By popupHost = By.Id("usercentrics-cmp-ui");
        private By acceptButton = By.CssSelector("#accept");

        public PrivacyPopup(IWebDriver driver) : base(driver) { }

        public void CloseIfPresent()
        {
            try
            {
                var shortWait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                shortWait.Until(d => d.FindElements(popupHost).Count > 0);

                IWebElement shadowHost = driver.FindElement(popupHost);
                ISearchContext shadowRoot = shadowHost.GetShadowRoot();
                IWebElement button = shadowRoot.FindElement(acceptButton);

                button.Click();
            }
            catch (WebDriverTimeoutException)
            {
            }
            catch (NoSuchElementException)
            {
            }
        }
    }
}