using NUnit.Framework;
using CSE2522_Assignment02_UIAutomation.Base;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        [Test]
        [Property("TestName", "TC004_1 - Alerts - Verification of the Alerts page")]
        public void TC004_1_Alerts_Verification_Of_The_Page()
        {
            GoTo(AlertsPage.Url);

            var page = new AlertsPage(Driver, Wait);

            Assert.That(page.GetHeaderText(), Does.Contain("Alerts"));
            Assert.That(page.AreButtonsVisible(), Is.True);
        }

        [Test]
        [Property("TestName", "TC004_2 - Alerts - Verification of the Alert text")]
        public void TC004_2_Alerts_Verify_Alert_Text()
        {
            GoTo(AlertsPage.Url);

            var page = new AlertsPage(Driver, Wait);

            page.ClickAlert();

            var alert = page.GetAlert();
            Assert.That(alert, Is.Not.Null);

            Assert.That(alert!.Text.ToLower(), Does.Contain("today"));
            alert.Accept();
        }

        [Test]
        [Property("TestName", "TC004_3 - Alerts - Verification of the Alert text depneding on the first alert")]
        public void TC004_3_Alerts_Verify_Confirm_Yes_No()
        {
            GoTo(AlertsPage.Url);

            var page = new AlertsPage(Driver, Wait);

            // YES path
            page.ClickConfirm();
            var confirm = page.GetAlert();
            Assert.That(confirm, Is.Not.Null);

            Assert.That(confirm!.Text.ToLower(), Does.Contain("do you agree"));
            confirm.Accept();

            var yesAlert = page.GetAlert();
            Assert.That(yesAlert, Is.Not.Null);
            Assert.That(yesAlert!.Text.Trim(), Is.EqualTo("Yes"));
            yesAlert.Accept();

            // NO path
            page.ClickConfirm();
            confirm = page.GetAlert();
            Assert.That(confirm, Is.Not.Null);

            Assert.That(confirm!.Text.ToLower(), Does.Contain("do you agree"));
            confirm.Dismiss();

            var noAlert = page.GetAlert();
            Assert.That(noAlert, Is.Not.Null);
            Assert.That(noAlert!.Text.Trim(), Is.EqualTo("No"));
            noAlert.Accept();
        }

        [Test]
        [Property("TestName", "TC004_4 - Alerts - Verification of the Alert prompt")]
        public void TC004_4_Alerts_Verify_Prompt_Accept_Dismiss()
        {
            GoTo(AlertsPage.Url);

            var page = new AlertsPage(Driver, Wait);

            // Accept prompt
            page.ClickPrompt();
            var prompt = page.GetAlert();
            Assert.That(prompt, Is.Not.Null);

            prompt!.SendKeys("ABC");
            prompt.Accept();

            var acceptResult = page.GetAlert();
            Assert.That(acceptResult, Is.Not.Null);
            Assert.That(acceptResult!.Text, Does.Contain("ABC"));
            acceptResult.Accept();

            // Dismiss prompt
            page.ClickPrompt();
            prompt = page.GetAlert();
            Assert.That(prompt, Is.Not.Null);

            prompt!.SendKeys("XYZ");
            prompt.Dismiss();

            var dismissResult = page.GetAlert();
            Assert.That(dismissResult, Is.Not.Null);
            Assert.That(dismissResult!.Text.ToLower(), Does.Contain("no answer"));
            dismissResult.Accept();
        }
    }
}
