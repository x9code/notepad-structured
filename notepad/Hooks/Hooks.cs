using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using notepad.Drivers;
using TechTalk.SpecFlow;

namespace NotepadPlusFinal.Hooks
{
    [Binding]
    public class Hooks
    {
        [BeforeScenario]
        public void StartApp()
        {
            DriverManager.LaunchApp();
        }

        [AfterScenario]
        public void StopApp()
        {
            DriverManager.app.Close();
        }

    }
}