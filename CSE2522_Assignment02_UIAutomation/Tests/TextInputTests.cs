using NUnit.Framework;
using CSE2522_Assignment02_UIAutomation.Base;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [Test(Description = "TC001_1 - Text Input - Verificaiton of the page")]
        public void TC001_1_TextInput_Verificaiton_Of_The_Page()
        {
            GoTo(TextInputPage.Url);

            var page = new TextInputPage(Driver, Wait);

            Assert.That(page.GetHeaderText(), Does.Contain("Text Input"));
            Assert.That(page.IsInputDisplayed(), Is.True);
            Assert.That(page.IsButtonDisplayed(), Is.True);

            string text = "Hello123";
            page.TypeText(text);
            page.ClickButton();

            Assert.That(page.GetButtonText(), Is.EqualTo(text));
        }
    }
}
