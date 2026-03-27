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
    public class UndoAndRedoStepDefinitions
    {
        UIActions actions = new UIActions();
        string afterUndo;
        string afterRedo;
        string originalText = "hello everyone, Good Morning";
        [When(@"the user deletes the text")]
        public void WhenTheUserDeletesTheText()
        {
            Thread.Sleep(2000);
            Point p1 = new Point(136, 97);
            Mouse.DoubleClick(p1);
            Keyboard.TypeSimultaneously(VirtualKeyShort.DELETE);
        }

        [When(@"the user performs undo the change")]
        public void WhenTheUserPerformsUndoTheChange()
        {
            Thread.Sleep(2000);
            actions.Undo();
            actions.SelectText();
            actions.CopyText();
            afterUndo =  actions.GetClipboardText();
        }

        [Then(@"the user verifies the text same as before")]
        public void ThenTheUserVerifiesTheTextSameAsBefore()
        {
            Assert.AreEqual(originalText, afterUndo,"failure occured");
           
        }

        [When(@"the user performs redo")]
        public void WhenTheUserPerformsRedo()
        {
            Thread.Sleep(2000);
            actions.Redo();
            actions.SelectText();
            actions.CopyText();
            afterRedo = actions.GetClipboardText();
        }

        [Then(@"the user verifies the text same as before undo")]
        public void ThenTheUserVerifiesTheTextSameAsBeforeUndo()
        {
            Assert.AreEqual(afterRedo, originalText,"performed redo");
        }
    }
}
