using NUnit.Framework;
using CSE2522_Assignment02_UIAutomation.Base;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [Test]
        [Description("TC002_1 - Sample App - Verification of the sample app page")]
        public void TC002_1_SampleApp_Verification_Of_The_Page()
        {
            GoTo(SampleAppPage.Url);

            var page = new SampleAppPage(Driver, Wait);

            Assert.That(page.GetHeaderText(), Does.Contain("Sample App"));
            Assert.That(page.IsUserNameDisplayed(), Is.True);
            Assert.That(page.IsPasswordDisplayed(), Is.True);
            Assert.That(page.IsLoginDisplayed(), Is.True);
        }

        [Test]
        [Description("TC002_2 - Sample App - Verification of a successful login")]
        public void TC002_2_SampleApp_Successful_Login()
        {
            GoTo(SampleAppPage.Url);

            var page = new SampleAppPage(Driver, Wait);

            page.Login("user1", "pwd"); // correct password is "pwd"

            Assert.That(page.GetStatus().ToLower(), Does.Contain("welcome"));
        }

        [Test]
        [Description("TC002_3 - Sample App - Verification of an unsuccessful login")]
        public void TC002_3_SampleApp_Unsuccessful_Login()
        {
            GoTo(SampleAppPage.Url);

            var page = new SampleAppPage(Driver, Wait);

            page.Login("user1", "wrong");

            Assert.That(page.GetStatus().ToLower(), Does.Contain("invalid"));
        }
    }
}
