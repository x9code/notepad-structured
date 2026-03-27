using System;
using System.Drawing;
using System.Threading;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using notepad.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace notepad.StepDefinitions
{
    [Binding]
    public class FindTheWordStepDefinitions
    {
        UIActions actions = new UIActions();
        string expectedText;
        [When(@"the user opens the find window")]
        public void WhenTheUserOpensTheFindWindow()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL,VirtualKeyShort.KEY_F);
        }

        [When(@"the user searches for the text ""([^""]*)""")]
        public void WhenTheUserSearchesForTheText(string everyone)
        {
            expectedText = everyone;
            Thread.Sleep(1000);
            Keyboard.Type(everyone);
            actions.ClickEnter();
            Thread.Sleep(1000);
            Point p = new Point(932,241);
            Mouse.Click(p);
            Thread.Sleep(1000);
        }

        [Then(@"the user verifies the text is highlighted successfully")]
        public void ThenTheUserVerifiesTheTextIsHighlightedSuccessfully()
        {
            actions.CopyText();
            string highlightText = actions.GetClipboardText();
            Assert.AreEqual(expectedText, highlightText, "didn't match");
        }
    }
}
