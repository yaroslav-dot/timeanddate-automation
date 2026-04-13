using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using System.Linq;

namespace TimeAndDateAutomation.Pages
{
    public class SettingsPopup : BasePage
    {
        private By popup = By.XPath("//div[contains(@class,'units') or contains(@id,'wt-units') or contains(@class,'wt-units')]");
        private By tempSelect = By.XPath("//select[contains(@id,'wt-unit-temp') or contains(@name,'unit-temp')]");
        private By saveButton = By.XPath("//button[contains(.,'Save') or contains(.,'save')]");
        private By optionCelsius = By.XPath("//option[contains(.,'Celsius') or contains(.,'°C')]");
        private By optionFahrenheit = By.XPath("//option[contains(.,'Fahrenheit') or contains(.,'°F')]");

        public SettingsPopup(IWebDriver driver) : base(driver) { }

        public void OpenSettings()
        {
            try
            {
                var candidates = driver.FindElements(By.XPath("//button[contains(@class,'settings') or contains(@title,'Settings') or contains(.,'Settings')]"));
                var btn = candidates.FirstOrDefault();
                if (btn == null)
                {
                    btn = driver.FindElements(By.XPath("//a[contains(.,'Settings') or contains(@href,'settings')]")).FirstOrDefault();
                }

                if (btn != null)
                {
                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", btn);
                    btn.Click();
                    wait.Until(ExpectedConditions.ElementIsVisible(popup));
                }
            }
            catch
            {
                // ignore — may not be present
            }
        }

        public void ChangeTemperatureUnit(string unit) // "C" or "F"
        {
            wait.Until(ExpectedConditions.ElementIsVisible(popup));
            var select = driver.FindElements(tempSelect).FirstOrDefault();
            if (select != null)
            {
                select.Click();
                if (unit == "C")
                {
                    var opt = select.FindElements(By.TagName("option")).FirstOrDefault(o => o.Text.Contains("Celsius") || o.Text.Contains("°C"));
                    opt?.Click();
                }
                else
                {
                    var opt = select.FindElements(By.TagName("option")).FirstOrDefault(o => o.Text.Contains("Fahrenheit") || o.Text.Contains("°F"));
                    opt?.Click();
                }
            }
            else
            {
                // fallback: site-specific handling
            }
        }

        public void Save()
        {
            var save = driver.FindElements(saveButton).FirstOrDefault();
            if (save != null)
            {
                save.Click();
                wait.Until(ExpectedConditions.InvisibilityOfElementLocated(popup));
            }
        }
    }
}
