using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TimeAndDateAutomation.Drivers
{
    public class DriverFactory
    {
        public IWebDriver CreateDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--incognito");

            return new ChromeDriver(options);
        }
    }
}
