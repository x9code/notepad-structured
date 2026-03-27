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
    public class ReplaceStepDefinitions
    {
        UIActions actions = new UIActions();
        string expectedText = "replace feature";
        [When(@"the user opens replace window")]
        public void WhenTheUserOpensReplaceWindow()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_H);
            Thread.Sleep(1000);
        }

        [When(@"the user enters new replace text ""([^""]*)""")]
        public void WhenTheUserEntersNewReplaceText(string feature)
        {
            Point p1 = new Point(473,293);
            Point p2 = new Point(463, 322);
            Point p3 = new Point(854, 321);
            Point p4 = new Point(931, 241);
            Mouse.DoubleClick(p1);
            actions.DeleteText();
            actions.EnterText("functionality");
            Mouse.Click(p2);
            actions.EnterText(feature);
            Mouse.Click(p3);
            Thread.Sleep(1000);
            Mouse.Click(p4);

        }
        [Then(@"the user verifies if the text is replaced")]
        public void ThenTheUserVerifiesIfTheTextIsReplaced()
        {
            actions.SelectText();
            actions.CopyText();
            string actualText = actions.GetClipboardText();
            Assert.AreEqual(expectedText, actualText);
        }

    }
}
