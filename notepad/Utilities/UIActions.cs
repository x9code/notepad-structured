using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;
using notepad.Drivers;
using NUnit.Framework;
using Tesseract;

namespace notepad.Utilities
{
    public class UIActions
    {
        public void ClickEnter()
        {
            Keyboard.Type(VirtualKeyShort.ENTER);
        }
        public void Click(AutomationElement element)
        {
            element.Click();
        }
        //public Bitmap CaptureStatusBarImage()
        //{
        //    var statusBar = DriverManager.mainWindow.FindFirstDescendant(
        //        cf => cf.ByClassName("msctls_statusbar32"));

        //    var bounds = statusBar.BoundingRectangle;

        //    // 👇 Crop LEFT portion (message area)
        //    //var croppedBounds = new FlaUI.Core.Shapes.Rectangle(
        //        bounds.Left,
        //        bounds.Top,
        //        bounds.Width / 3,   // adjust if needed
        //                            // Remove this line as FlaUI.Core.Shapes does not exist and is not needed
        //                            // using FlaUI.Core.Shapes;
        //        bounds.Height
        //    );

        //    //return Capture.Rectangle(croppedBounds);
        //}
        public Bitmap ResizeImage(Bitmap img, int scale = 3)
        {
            return new Bitmap(img, new Size(img.Width * scale, img.Height * scale));
        }
        public static string ExtractTextFromImage(Bitmap image)
        {
            string tessPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

            using (var engine = new TesseractEngine(tessPath, "eng", EngineMode.Default))
            {
                using (var ms = new MemoryStream())
                {
                    image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Position = 0;

                    using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                    using (var page = engine.Process(pix, PageSegMode.SingleLine)) // 👈 IMPORTANT
                    {
                        return page.GetText().Trim();
                    }
                }
            }
        }
        //public void VerifySearchNotFoundUsingOCR()
        //{
        //    ////var img = CaptureStatusBarImage();

        //    img = ResizeImage(img, 3);   // 👈 IMPORTANT
        //    img.Save("debug.png");       // 👈 check this manually

        //    string ocrText = ExtractTextFromImage(img);

        //    Console.WriteLine("OCR RAW: [" + ocrText + "]");

        //    var clean = ocrText.ToLower()
        //                       .Replace("1", "i")
        //                       .Replace("'", "")
        //                       .Trim();

        //    Assert.IsTrue(
        //        clean.Contains("find") || clean.Contains("cant"),
        //        $"Expected search-not-found message, but got: {ocrText}"
        //    );
        //}
        public void SaveFile()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_S);
        }
        public void EnterText(string text)
        {
            //Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
            //Keyboard.Type(VirtualKeyShort.DELETE);
            Keyboard.Type(text);
        }
        public void SelectText()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
        }
        public void CopyText()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_C);
        }
        public void PasteText()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_V);
        }
        public void DeleteText()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.DELETE);
        }
        public void VerifyFileSaved(string filePath)
        {
            int retry = 5;

            while (retry-- > 0)//postincremenet--5,4,3,2,1
            {
                if (File.Exists(filePath))
                {
                    Assert.Pass("File saved successfully");
                    return;
                }
                Thread.Sleep(1000);
            }

            Assert.Fail("File was not saved successfully");
        }
        public void VerifyElementDisplayed(AutomationElement element)
        {
            int retry = 5;
            bool isDisplayed = false;
            while (retry-- > 0)
            {
                if (element != null && !element.Properties.IsOffscreen.Value)
                {
                    isDisplayed = true;
                    break;
                }
                Thread.Sleep(1000);
            }

            Assert.IsTrue(isDisplayed, "Element is not displayed");
        }
        public void OpenNewFile()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_N);
        }
        public string GetClipboardText()
        {
            string result = "";
            var thread = new Thread(() =>
            {
                if (System.Windows.Forms.Clipboard.ContainsText())
                {
                    result = System.Windows.Forms.Clipboard.GetText();
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            return result;
        }
        public string CopyTextAfterDelete()
        {
            SelectText();
            CopyText();
            return GetClipboardText();
        }
        public void Undo()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL,VirtualKeyShort.KEY_Z);
        }
        public void Redo()
        {
            Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_Y);
        }
        public void VerifyTextDisplayed(AutomationElement element)
        {
            int retry = 5;
            bool isTextPresent = false;

            while (retry-- > 0)
            {
                var text = element?.AsTextBox().Text;

                if (!string.IsNullOrEmpty(text))
                {
                    isTextPresent = true;
                    break;
                }

                Thread.Sleep(1000);
            }

            Assert.IsTrue(isTextPresent, "Text is not displayed");
        }
    }
}