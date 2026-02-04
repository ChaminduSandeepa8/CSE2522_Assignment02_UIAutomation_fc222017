using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class SampleAppPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public const string Url = "sampleapp";

        public SampleAppPage(IWebDriver driver, WebDriverWait wait)
        {
            _driver = driver;
            _wait = wait;
        }

        private By Header => By.CssSelector("h3");

        // ✅ Most reliable locators for UITestingPlayground Sample App
        private By UserName => By.CssSelector("#username, #UserName, input[name='UserName'], input[id*='user' i]");
        private By Password => By.CssSelector("#password, #Password, input[name='Password'], input[id*='pass' i]");
        private By LoginBtn => By.CssSelector("#login, button[id='login'], button[type='submit']");
        private By StatusLabel => By.CssSelector("#loginstatus, #loginStatus, div#loginstatus");

        private IWebElement WaitVisible(By by) =>
            _wait.Until(ExpectedConditions.ElementIsVisible(by));

        private IWebElement WaitClickable(By by) =>
            _wait.Until(ExpectedConditions.ElementToBeClickable(by));

        // ✅ Extra: wait until the Sample App page is fully loaded
        public void WaitForPage()
        {
            WaitVisible(Header);
            WaitVisible(UserName);
            WaitVisible(Password);
            WaitVisible(LoginBtn);
        }

        public string GetHeaderText() => WaitVisible(Header).Text;

        public bool IsUserNameDisplayed()
        {
            WaitForPage();
            return WaitVisible(UserName).Displayed;
        }

        public bool IsPasswordDisplayed()
        {
            WaitForPage();
            return WaitVisible(Password).Displayed;
        }

        public bool IsLoginDisplayed()
        {
            WaitForPage();
            return WaitVisible(LoginBtn).Displayed;
        }

        public void Login(string user, string pass)
        {
            WaitForPage();

            var u = WaitVisible(UserName);
            u.Clear();
            u.SendKeys(user);

            var p = WaitVisible(Password);
            p.Clear();
            p.SendKeys(pass);

            WaitClickable(LoginBtn).Click();
        }

        public string GetStatus()
        {
            return WaitVisible(StatusLabel).Text;
        }
    }

    internal static class ExpectedConditions
    {
        public static Func<IWebDriver, IWebElement?> ElementIsVisible(By locator)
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

        public static Func<IWebDriver, IWebElement?> ElementToBeClickable(By locator)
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
    }
}
