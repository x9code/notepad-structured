using System;
using System.Drawing;
using System.Windows.Automation;
using FlaUI.Core.Input;
using notepad.Drivers;
using notepad.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;

namespace notepad.StepDefinitions
{
    [Binding]
    public class CloseWithoutSavingStepDefinitions
    {
        UIActions actions = new UIActions();

        [When(@"the user enters text ""([^""]*)"" on the text field")]
        public void WhenTheUserEntersTextOnTheTextField(string p0)
        {
            actions.EnterText(p0);
        }

        [When(@"the user clicks cross icon to close the file")]
        public void WhenTheUserClicksCrossIconToCloseTheFile()
        {
            Point p1 = new Point(1267, 35);
            Mouse.Click(p1);
        }

        [Then(@"the user verifies the save alert is displayed successsfully")]
        public void ThenTheUserVerifiesTheSaveAlertIsDisplayedSuccesssfully()
        {
            var desktop = DriverManager.automation.GetDesktop();

            var saveDialog = desktop.FindFirstDescendant(cf =>
                cf.ByControlType(FlaUI.Core.Definitions.ControlType.Window)
                  .And(cf.ByName("Save"))
            );
            Assert.IsNotNull(saveDialog, "Save dialog is NOT displayed");
        }
    }
}
