using NUnit.Framework;
using CSE2522_Assignment02_UIAutomation.Base;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [Test(Description = "TC003_1 - Client Side Delay - Verificaiton of the page")]
        public void TC003_1_ClientSideDelay_Verificaiton_Of_The_Page()
        {
            GoTo(ClientSideDelayPage.Url);

            var page = new ClientSideDelayPage(Driver, Wait);

            Assert.That(page.GetHeaderText(), Does.Contain("Client Side Delay"));
            Assert.That(page.IsTriggerButtonDisplayed(), Is.True);

            page.ClickTrigger();

            var banner = page.WaitAndGetBannerText();
            Assert.That(banner, Does.Contain("Data calculated on the client side"));
        }
    }
}
    