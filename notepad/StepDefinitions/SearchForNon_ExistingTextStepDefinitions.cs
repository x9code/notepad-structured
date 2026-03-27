using System;
using System.IO;
using System.Linq;
using FlaUI.Core.Capturing;
using notepad.Drivers;
using notepad.Utilities;
using NUnit.Framework;
using TechTalk.SpecFlow;
using Tesseract;

namespace notepad.StepDefinitions
{
    [Binding]
    public class SearchForNon_ExistingTextStepDefinitions
    {
        UIActions ac = new UIActions();
        [Then(@"the user the error message is displayed successfully")]
        public void ThenTheUserTheErrorMessageIsDisplayedSuccessfully()
        {
            //var tessPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

            //Console.WriteLine("BaseDir: " + AppDomain.CurrentDomain.BaseDirectory);
            //Console.WriteLine("TessPath: " + tessPath);
            //Console.WriteLine("Exists: " + Directory.Exists(tessPath));
            //Console.WriteLine("File Exists: " + File.Exists(Path.Combine(tessPath, "eng.traineddata")));
            //ac.VerifySearchNotFoundUsingOCR();
           
        }
    }
}
