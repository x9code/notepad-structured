using System;
using FlaUI.Core.WindowsAPI;
using TechTalk.SpecFlow;
using System.Drawing;
using FlaUI.Core.Input;
using notepad.Utilities;
using notepad.UIElements;
using System.Threading;
using NUnit.Framework;

namespace notepad.StepDefinitions
{
    
    [Binding]
    public class ReplaceTextStepDefinitions
    {
        string expectedText = "i'm deepak and i'm at PIC";
        UIActions actions = new UIActions();
        [When(@"the user selects text ""([^""]*)""")]
        public void WhenTheUserSelectsText(string text)
        {
            Thread.Sleep(2000);
            Point p1 = new Point(265,97);
            Mouse.DoubleClick(p1);
            Keyboard.TypeSimultaneously(VirtualKeyShort.DELETE);
        }

        [When(@"the user enters new text ""([^""]*)""")]
        public void WhenTheUserEntersNewText(string pic)
        {
            Thread.Sleep(2000);
            actions.EnterText(pic);
        }

        [When(@"the user saves the file")]
        public void WhenTheUserSavesTheFile()
        {
            Thread.Sleep(1000);
            actions.SaveFile();
        }

        [Then(@"the user verifies if the text is replaced successfully")]
        public void ThenTheUserVerifiesIfTheTextIsReplacedSuccessfully()
        {
            actions.SelectText();
            actions.CopyText();
            string actualText = actions.GetClipboardText();
            Assert.AreEqual(expectedText, actualText);
        }
    }
}
