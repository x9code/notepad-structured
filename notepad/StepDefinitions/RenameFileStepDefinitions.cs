using System;
using System.Runtime.InteropServices;
using System.Threading;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using notepad.Drivers;
using notepad.UIElements;
using notepad.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace notepad.StepDefinitions
{
    [Binding]
    public class RenameFileStepDefinitions
    {
        UIActions actions = new UIActions();

        [When(@"the user open text file as ""([^""]*)""")]
        public void WhenTheUserOpenTextFileAs(string filename)
        {
            
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_O);
            Thread.Sleep(2000);
            Keyboard.Type(filename);
            actions.ClickEnter();
            Thread.Sleep(2000);
        }
        [When(@"user enters text ""([^""]*)"" on the textfield")]
        public void WhenUserEntersTextOnTheTextfield(string p0)
        {
            actions.SelectText();
            actions.DeleteText();
            actions.EnterText(p0);
        }
        [When(@"the user clicks save_as")]
        public void WhenTheUserClicksSave_As()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.ALT, VirtualKeyShort.KEY_S);
            Thread.Sleep(1000);
        }

        [When(@"user renames the file as ""([^""]*)""")]
        public void WhenUserRenamesTheFileAs(string newname)
        {
            Keyboard.Type(newname);
            actions.ClickEnter();
            Thread.Sleep(2000);
        }

        [Then(@"the user verifies the file name changed successfully")]
        public void ThenTheUserVerifiesTheFileNameChangedSuccessfully()
        {
            var newTabName=HomePage.ActiveTab?.Name;
            Console.WriteLine(newTabName);
            Assert.AreEqual("bye.txt", newTabName,"hello, you are wrong");
        }
    }
}
