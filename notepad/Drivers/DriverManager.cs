using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;

namespace notepad.Drivers
{
    public class DriverManager
    {
        public static Application app;
        public static UIA3Automation automation;
        public static Window mainWindow;

        public static void LaunchApp()
        {
            app = Application.Launch("C:\\Program Files\\Notepad++\\notepad++.exe");
            automation = new UIA3Automation();
            mainWindow = app.GetMainWindow(automation);
            mainWindow.Focus();
        }
    }
}