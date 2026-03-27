using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using notepad.Drivers;
using notepad.Utilities;

namespace notepad.UIElements
{
    public class HomePage
    {
        // public static AutomationElement NewOption = ElementHelper.FindByAutomationId("41001");bcoz we are using keys as this didn't work
        public static AutomationElement TextEditor
        {
            get
            {
                return ElementHelper.FindByName("");
            }
        }
        //public static AutomationElement SaveAs = ElementHelper.FindByName("Save As...");bcoz we are using keys as this didn't work

        public static AutomationElement FileMenu
        {
            get
            {
                return ElementHelper.FindByName("File");
            }
        }

        public static AutomationElement OpenDialogBox
        {
            get
            {
                return ElementHelper.FindByAutomationId("TitleBar");
            }
        }
        public static AutomationElement FilenameTextBox
        {
            get
            {
                var desktop = DriverManager.automation.GetDesktop();

                var saveWindow = desktop.FindFirstDescendant(cf => cf.ByName("Save As"));

                return saveWindow?.FindFirstDescendant(cf => cf.ByAutomationId("1001"));
            }
        }

        public static AutomationElement SaveButton
        {
            get
            {
                var desktop = DriverManager.automation.GetDesktop();
                return desktop.FindFirstDescendant(cf => cf.ByName("Save"));
            }
        }

        public static AutomationElement ActiveTab
        {
            get
            {
                return DriverManager.mainWindow.FindFirstDescendant(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.TabItem));
            }
        }




    }
}