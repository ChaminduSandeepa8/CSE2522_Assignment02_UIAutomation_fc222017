// Ensure you have installed the Selenium.WebDriver and Selenium.Support NuGet packages.
// You can do this in Visual Studio via:
// Tools > NuGet Package Manager > Manage NuGet Packages for Solution...
// Then search for and install:
//   - Selenium.WebDriver
//   - Selenium.Support

using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace CSE2522_Assignment02_UIAutomation.Base
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver = null!;
        protected WebDriverWait Wait = null!;

        protected const string BaseUrl = "https://uitestingplayground.com/";

        [SetUp]
        public void SetUp()
        {
            var options = new ChromeOptions();
            options.AddArgument("start-maximized");

            Driver = new ChromeDriver(options);
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                Driver?.Quit();
                Driver?.Dispose();
            }
            catch { }
        }

        // ---------- Common Wait Helpers ----------
        protected IWebElement WaitForVisible(By locator) =>
            Wait.Until(driver =>
            {
                var element = driver.FindElement(locator);
                return element.Displayed ? element : null;
            });

        protected IWebElement WaitForClickable(By locator) =>
            Wait.Until(driver =>
            {
                var element = driver.FindElement(locator);
                return (element.Displayed && element.Enabled) ? element : null;
            });

        protected void GoTo(string relativeUrl)
        {
            Driver.Navigate().GoToUrl(BaseUrl + relativeUrl.TrimStart('/'));
        }

        protected IAlert SwitchToAlert() =>
            Wait.Until(d => d.SwitchTo().Alert());

        protected string GetAlertText() => SwitchToAlert()?.Text ?? string.Empty;

        protected void AcceptAlert() => SwitchToAlert().Accept();

        protected void DismissAlert() => SwitchToAlert().Dismiss();
    }
}
