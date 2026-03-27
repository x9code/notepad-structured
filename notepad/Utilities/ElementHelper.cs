using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using notepad.Drivers;

namespace notepad.Utilities
{
    public class ElementHelper
    {
        public static AutomationElement FindByName(string name)
        {
            return DriverManager.mainWindow.FindFirstDescendant(cf => cf.ByName(name));
        }

        public static AutomationElement FindByAutomationId(string id)
        {
            return DriverManager.mainWindow.FindFirstDescendant(cf => cf.ByAutomationId(id));
        }


    }
}