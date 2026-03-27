using System;
using System.Threading;
using System.Windows.Forms;
using FlaUI.Core.Input;
using notepad.UIElements;
using notepad.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace notepad.StepDefinitions
{
    [Binding]
    public class CopyAndPasteStepDefinitions
    {
        UIActions actions = new UIActions();
        string copiedText;
        string pastedText;
        [When(@"user enters text ""([^""]*)""")]
        public void WhenUserEntersText(string hello)
        {
            actions.EnterText(hello);
        }

        [When(@"user selects the whole text")]
        public void WhenUserSelectsTheWholeText()
        {
            Thread.Sleep(2000);
            actions.SelectText();
        }

        [When(@"user copies the text")]
        public void WhenUserCopiesTheText()
        {
            Thread.Sleep(2000);
            actions.CopyText();
            copiedText = actions.GetClipboardText();
            if (copiedText != null)
            {
                Console.WriteLine("copied text not null");
            }
        }

        [When(@"user creates new file")]
        public void WhenUserCreatesNewFile()
        {
            Thread.Sleep(2000);
            actions.OpenNewFile();
        }

        [When(@"user pastes the text in the new file")]
        public void WhenUserPastesTheTextInTheNewFile()
        {
            Thread.Sleep(2000);
            actions.PasteText();
            Thread.Sleep(2000);
            pastedText = actions.GetClipboardText();
            if (pastedText != null)
            {
                Console.WriteLine("pasted text not null");
            }

        }

        [Then(@"user verifies both the texts are same")]
        public void ThenUserVerifiesBothTheTextsAreSame()
        {
            Assert.AreEqual(copiedText, pastedText, "Copied and pasted text do not match");
            Console.WriteLine(copiedText);
            Console.WriteLine(pastedText);
            
        }
    }
}
