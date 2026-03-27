using System;

using System.IO;

using System.Threading;

using FlaUI.Core;

using FlaUI.Core.Input;

using FlaUI.Core.WindowsAPI;

using FlaUI.UIA3;

using Gherkin.CucumberMessages.Types;

using LivingDoc.Dtos;

using notepad.Drivers;

using notepad.UIElements;

using notepad.Utilities;

using TechTalk.SpecFlow;

namespace NotepadPlus.StepDefinitions

{

    [Binding]

    public class CreateAndSaveAFileStepDefinitions

    {

        UIActions actions = new UIActions();

        private string saved_filename;


        [When(@"user clicks on file_menu in home page")]

        public void WhenUserClicksOnFile_MenuInHomePage()

        {

            actions.Click(HomePage.FileMenu);

        }

        [When(@"user clicks on new")]

        public void WhenUserClickOnNewInHomePage()

        {

            Keyboard.TypeSimultaneously(

                VirtualKeyShort.CONTROL,

                VirtualKeyShort.KEY_N);

        }

        [When(@"user enters on TextEditor in home page as ""([^""]*)""")]

        public void WhenUserEntersOnTextEditorInHomePageAs(string text)

        {

            actions.EnterText(text);

        }

        [When(@"user clicks on save_as")]

        public void WhenUserClicksOnSave_AsInHomePage()

        {

            Keyboard.TypeSimultaneously(

                VirtualKeyShort.CONTROL,

                VirtualKeyShort.ALT,

                VirtualKeyShort.KEY_S);

        }

        [When(@"user enters FilenameTextBox in home page as ""([^""]*)""")]

        public void WhenUserEntersFilenameTextBoxInHomePageAs(string filename)

        {

            saved_filename = filename;

            actions.EnterText(filename);

        }

        [When(@"user clicks on save_button in home page")]

        public void WhenUserClicksOnSave_ButtonInHomePage()

        {
            actions.ClickEnter();
        }

        [Then(@"user verifies file is saved successfully")]

        public void ThenFileShouldBeSavedSuccessfully()

        {

            string folder = @"C:\Users\320314705\OneDrive - Philips\Documents\Visual Studio 2022\MyDoc";

            string filePath = Path.Combine(folder, saved_filename);

            actions.VerifyFileSaved(filePath);

        }

    }

}

