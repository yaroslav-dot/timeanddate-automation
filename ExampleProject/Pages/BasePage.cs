using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace TimeAndDateAutomation.Pages
{
    public class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        public BasePage(IWebDriver driver, int waitSeconds = 20)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(waitSeconds));
        }

        protected IWebElement WaitAndFind(By locator)
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }
    }
}
