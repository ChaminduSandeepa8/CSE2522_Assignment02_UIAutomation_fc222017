using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class AlertsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public const string Url = "alerts";

        public AlertsPage(IWebDriver driver, WebDriverWait wait)
        {
            _driver = driver;
            _wait = wait;
        }

        private By Header => By.CssSelector("h3");

        private By AlertBtn => By.Id("alertButton");
        private By ConfirmBtn => By.Id("confirmButton");
        private By PromptBtn => By.Id("promptButton");

        private static Func<IWebDriver, IWebElement?> ElementIsVisible(By locator)
        {
            return driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);
                    return element.Displayed ? element : null;
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            };
        }

        private static Func<IWebDriver, IWebElement?> ElementToBeClickable(By locator)
        {
            return driver =>
            {
                try
                {
                    var element = driver.FindElement(locator);
                    return (element != null && element.Displayed && element.Enabled) ? element : null;
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            };
        }

        private IWebElement WaitVisible(By by) => _wait.Until(ElementIsVisible(by));
        private IWebElement WaitClickable(By by) => _wait.Until(ElementToBeClickable(by));

        public string GetHeaderText() => WaitVisible(Header).Text;

        public bool AreButtonsVisible() =>
            WaitVisible(AlertBtn).Displayed &&
            WaitVisible(ConfirmBtn).Displayed &&
            WaitVisible(PromptBtn).Displayed;

        public void ClickAlert() => WaitClickable(AlertBtn).Click();
        public void ClickConfirm() => WaitClickable(ConfirmBtn).Click();
        public void ClickPrompt() => WaitClickable(PromptBtn).Click();

        public IAlert GetAlert() => _wait.Until(d => d.SwitchTo().Alert());
    }
}
