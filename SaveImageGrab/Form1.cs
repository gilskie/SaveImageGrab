using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SaveImageGrab
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void startCapture_Click(object sender, EventArgs e)
        {            
            if (GlobalVariables.deleteProfileOnLoad)
            {
                try
                {
                    string folderPath = GlobalVariables.tempPath + GlobalVariables.SeleniumProfileName;

                    if (Directory.Exists(folderPath))
                    {
                        Directory.Delete(folderPath, recursive: true);
                        logMessage.Text = "Chrome profile deleted successfully.";
                    }
                    else
                    {
                        logMessage.Text = "Chrome profile deletion skipped. Either the flag is set to false or the profile folder does not exist.";
                    }
                }
                catch (UnauthorizedAccessException ex)
                {
                    logMessage.Text = "Access denied: " + ex.Message;
                }
                catch (IOException ex)
                {
                    logMessage.Text = "IO error: " + ex.Message;
                }
                catch (Exception ex)
                {
                    logMessage.Text = "Error: " + ex.Message;
                }
            }

            ChromeOptions options = new ChromeOptions();
            options.AddArgument(@"user-data-dir=" + GlobalVariables.tempPath + GlobalVariables.SeleniumProfileName);

            string[] SplitText = null;
            
            if (GlobalVariables.useMobileSimulator)
            {
                RunMobileSimulator(options, SplitText);
            }

            else
            {
                RunWebSimulator(options, SplitText);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        void RunMobileSimulator(ChromeOptions options, string[] SplitText)
        {
            using (IWebDriver driver = new ChromeDriver(options))
            {
                driver.Navigate().GoToUrl(GlobalVariables.GrabMobileSimLink);
                driver.Manage().Window.Maximize();
                
                Thread.Sleep(GlobalVariables.threadSleepMobileSimulator);

                StringBuilder sb = new System.Text.StringBuilder();

                storeName.Text = "Grab Simulation Store";

                Process[] chromeProcess = Process.GetProcessesByName("chrome");
                ITakesScreenshot screenshotDriver = driver as ITakesScreenshot;

                foreach (string line in File.ReadLines(GlobalVariables.GrabMobileSimLinkFilePath))
                {
                    try
                    {
                        SplitText = line.Split('\t');

                        GlobalVariables.notFoundProduct = SplitText[0];
                        IWebElement element = driver.FindElement(By.XPath("//div[contains(text(), '" + SplitText[0] + "')]"));

                        bool isDisplayed = element.Displayed;


                        productName.Text = SplitText[0];
                        if (isDisplayed)
                        {
                            CreateLogReportWithView(SplitText[0], isDisplayed, false, sb);

                            if (chromeProcess.Length > 0)
                            {
                                IntPtr handle = chromeProcess[0].MainWindowHandle;
                                SetForegroundWindow(handle);

                                SendKeys.SendWait("^f");
                                System.Threading.Thread.Sleep(50);

                                SendKeys.SendWait(SplitText[0]);
                                SendKeys.SendWait("{ENTER}");

                                int count = System.Text.RegularExpressions.Regex.Matches(SplitText[0], SplitText[0]).Count;
                                CaptureScreenshot(SplitText[0].Replace(" ", "_"), screenshotDriver, "GrabMobileEmulator_");
                            }
                            logMessage.Text = "Product found: " + SplitText[0];
                        }
                    }
                    catch (NoSuchElementException ex)
                    {
                        productName.Text = GlobalVariables.notFoundProduct;
                        logMessage.Text = "Error: " + ex.Message;

                        CreateLogReportWithView(GlobalVariables.notFoundProduct, false, false, sb);
                    }
                    catch (Exception ex)
                    {
                        logMessage.Text = "Error: " + ex.Message;
                    }
                }

                driver.Quit();

                CreateLogReportWithView("", false, true, sb);

                MessageBox.Show("Product Name search completed!");

                this.Close();
            }
        }       

        void RunWebSimulator(ChromeOptions options, string[] SplitText)
        {
            using (IWebDriver driver = new ChromeDriver(options))
            {
                driver.Navigate().GoToUrl("https://www.google.com");
                driver.Manage().Window.Maximize();
                Thread.Sleep(GlobalVariables.threadSleepWebSimulator);

                StringBuilder sb = new System.Text.StringBuilder();

                Process[] chromeProcess = Process.GetProcessesByName("chrome");
                ITakesScreenshot screenshotDriver = driver as ITakesScreenshot;

                foreach (string line in File.ReadLines(GlobalVariables.GrabWebLinkFilePath))
                {
                    try
                    {
                        
                        SplitText = line.Split('\t');

                        storeName.Text = SplitText[0];
                        productName.Text = SplitText[1];

                        if (SplitText.Length == 2)
                        {
                            if (!driver.Url.Contains(SplitText[0]))
                            {
                                driver.Navigate().GoToUrl(GlobalVariables.GrabWebLink + "/" + SplitText[0]);
                                Thread.Sleep(GlobalVariables.threadSleepWebSimulator);
                            }

                            GlobalVariables.notFoundProduct = SplitText[1];
                            IWebElement element = driver.FindElement(By.XPath("//p[contains(text(), '" + SplitText[1] + "')]"));

                            bool isDisplayed = element.Displayed;

                            if (isDisplayed)
                            {
                                CreateLogReportWithView(SplitText[1], isDisplayed, false, sb);

                                if(chromeProcess.Length > 0)
                                {
                                    IntPtr handle = chromeProcess[0].MainWindowHandle;
                                    SetForegroundWindow(handle);

                                    SendKeys.SendWait("^f");
                                    System.Threading.Thread.Sleep(50);

                                    SendKeys.SendWait(SplitText[1]);
                                    SendKeys.SendWait("{ENTER}");

                                    int count = System.Text.RegularExpressions.Regex.Matches(SplitText[1], SplitText[1]).Count;
                                    CaptureScreenshot(SplitText[1].Replace(" ", "_"), screenshotDriver, "GrabWebEmulator_");
                                }

                                logMessage.Text = "Product found: " + SplitText[1];
                            }
                            
                            Thread.Sleep(GlobalVariables.threadSleepWebProductSearch);
                        }
                    }
                    catch (NoSuchElementException ex)
                    {
                        productName.Text = GlobalVariables.notFoundProduct;
                        logMessage.Text = "Error: " + ex.Message;

                        CreateLogReportWithView(GlobalVariables.notFoundProduct, false, false, sb);
                    }
                    catch (Exception ex)
                    {
                        logMessage.Text = "Error: " + ex.Message;
                    }
                }

                driver.Quit();

                CreateLogReportWithView("", false, true, sb);

                MessageBox.Show("Product Name search completed!");

                this.Close();
            }
        }        

        void CaptureScreenshot(string fileName, ITakesScreenshot screenshotDriver, string emulatorType)
        {
            Screenshot screenshot = screenshotDriver.GetScreenshot();

            string completeImageName = emulatorType + fileName + ".png";
            string filePath = Path.Combine(GlobalVariables.ImageSaveFilePath, completeImageName);
            imageName.Text = completeImageName;

            screenshot.SaveAsFile(filePath);
        }

        void CreateLogReportWithView(string searchName, bool foundStatus, bool forDisplay, StringBuilder sb)
        {
            if (!forDisplay)
            {
                sb.Append(searchName + " => " + foundStatus.ToString() + "\r\n");
            }

            else
            {
                string finalString = sb.ToString();
                string filePath = Path.Combine(GlobalVariables.tempPath, "NameList.txt");

                File.WriteAllText(filePath, finalString);
                Process.Start(@"C:\Windows\System32\notepad.exe", filePath);
            }
        }
    }

    public static class GlobalVariables
    {
        public static string GrabMobileSimLinkFilePath = ConfigurationManager.AppSettings["GrabMobileSimLinkFilePath"];
        public static string GrabWebLinkFilePath = ConfigurationManager.AppSettings["GrabWebLinkFilePath"];
        public static string GrabMobileSimLink = ConfigurationManager.AppSettings["GrabMobileSimLink"];
        public static string GrabWebLink = ConfigurationManager.AppSettings["GrabWebLink"];
        public static string SeleniumProfileName = ConfigurationManager.AppSettings["SeleniumProfileName"];
        public static string ImageSaveFilePath = ConfigurationManager.AppSettings["ImageSaveFilePath"];
        public static string tempPath = Path.GetTempPath();
        public static string notFoundProduct = "";

        public static int threadSleepMobileSimulator = int.Parse(ConfigurationManager.AppSettings["threadSleepMobileSimulator"]);
        public static int threadSleepWebSimulator = int.Parse(ConfigurationManager.AppSettings["threadSleepWebSimulator"]);
        public static int threadSleepWebProductSearch = int.Parse(ConfigurationManager.AppSettings["threadSleepWebProductSearch"]);

        public static bool useMobileSimulator = bool.Parse(ConfigurationManager.AppSettings["useMobileSimulator"]);
        public static bool deleteProfileOnLoad = bool.Parse(ConfigurationManager.AppSettings["DeleteProfileOnLoad"]);
      
    }        
    }
