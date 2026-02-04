using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class TextInputPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Page URL (relative)
        public const string Url = "textinput";

        public TextInputPage(IWebDriver driver, WebDriverWait wait)
        {
            _driver = driver;
            _wait = wait;
        }

        private By Header => By.CssSelector("h3");
        private By Input => By.Id("newButtonName");
        private By Button => By.Id("updatingButton");

        private IWebElement WaitVisible(By by) => _wait.Until(driver => {
    var element = driver.FindElement(by);
    return element.Displayed ? element : null;
});
private IWebElement WaitClickable(By by) => _wait.Until(driver => {
    var element = driver.FindElement(by);
    return (element.Displayed && element.Enabled) ? element : null;
});

        public string GetHeaderText() => WaitVisible(Header).Text;

        public bool IsInputDisplayed() => WaitVisible(Input).Displayed;
        public bool IsButtonDisplayed() => WaitVisible(Button).Displayed;

        public void TypeText(string text)
        {
            var el = WaitVisible(Input);
            el.Clear();
            el.SendKeys(text);
        }

        public void ClickButton() => WaitClickable(Button).Click();

        public string GetButtonText() => WaitVisible(Button).Text;
    }
}
