using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class ClientSideDelayPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public const string Url = "clientdelay";

        public ClientSideDelayPage(IWebDriver driver, WebDriverWait wait)
        {
            _driver = driver;
            _wait = wait;
        }

        private By Header => By.CssSelector("h3");
        private By TriggerButton => By.Id("ajaxButton"); // common on UITPG
        private By TriggerFallback => By.XPath("//button[contains(.,'Button')]");
        private By Banner => By.CssSelector(".alert-success, #content");

        private IWebElement ElementIsVisible(By by)
        {
            return _wait.Until(driver =>
            {
                var element = driver.FindElement(by);
                return (element != null && element.Displayed) ? element : null;
            });
        }

        private IWebElement ElementToBeClickable(By by)
        {
            return _wait.Until(driver =>
            {
                var element = driver.FindElement(by);
                return (element != null && element.Displayed && element.Enabled) ? element : null;
            });
        }

        private IWebElement WaitVisible(By by) => ElementIsVisible(by);
        private IWebElement WaitClickable(By by) => ElementToBeClickable(by);

        public string GetHeaderText() => WaitVisible(Header).Text;

        public bool IsTriggerButtonDisplayed()
        {
            try { return WaitVisible(TriggerButton).Displayed; }
            catch { return WaitVisible(TriggerFallback).Displayed; }
        }

        public void ClickTrigger()
        {
            try { WaitClickable(TriggerButton).Click(); }
            catch { WaitClickable(TriggerFallback).Click(); }
        }

        public string WaitAndGetBannerText()
        {
            var el = WaitVisible(Banner);
            return el.Text;
        }
    }
}
