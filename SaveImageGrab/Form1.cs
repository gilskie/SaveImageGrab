using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace SaveImageGrab
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            if (GlobalVariables.useGrabMobileSimulator)
            {
                this.Text = "Save Images From Grab (Mobile Simulator)";
            }
            else
            {
                this.Text = "Save Images From Grab (Web Simulator)";
            }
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

            if (GlobalVariables.useGrabMobileSimulator)
            {
                startCapture.Enabled = false;
                RunMobileSimulator(options, SplitText);
            }

            else
            {
                startCapture.Enabled = false;
                RunWebSimulator(options, SplitText);
            }

            if (GlobalVariables.usePandaWebSimulator)
            {
                startCapture.Enabled = false;
                RunPandaWebSimulator(options, SplitText);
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

                if(GlobalVariables.GrabMobileSimLinkFilePath.Length == 0)
                {                    
                    IReadOnlyCollection<IWebElement> foodElements = driver.FindElements(By.CssSelector($"div.{GlobalVariables.GrabMobileSimClassName}"));

                    List<string> foodNames = foodElements.Select(element => element.Text).ToList();
                   
                    foreach (var foodName in foodNames)
                    {
                        
                        if (foodName.Length > 0)
                        {
                            CreateLogReportWithView(foodName, true, false, sb);
                            if (chromeProcess.Length > 0)
                            {
                                IntPtr handle = chromeProcess[0].MainWindowHandle;
                                SetForegroundWindow(handle);

                                //ctrl+f then search product name!
                                SendKeys.SendWait("^f");
                                Thread.Sleep(50);

                                SendKeys.SendWait(foodName);
                                Thread.Sleep(50);
                                CaptureScreenshot(foodName + " img", screenshotDriver, "GrabMobile_");                                
                            }
                        }
                    }
                }
                else
                {
                    foreach (string line in File.ReadLines(GlobalVariables.GrabMobileSimLinkFilePath))
                    {
                        try
                        {
                            SplitText = line.Split('\t');

                            GlobalVariables.notFoundProduct = SplitText[0];

                            //search for specific product name based on div tag!
                            IWebElement element = driver.FindElement(By.XPath("//div[contains(text(), '" + SplitText[0] + "')]"));

                            //extract all content from page for counting of product names later!
                            string pageSource = driver.FindElement(By.TagName("body")).Text;

                            bool isDisplayed = element.Displayed;

                            productName.Text = SplitText[0];
                            if (isDisplayed)
                            {
                                CreateLogReportWithView(SplitText[0], isDisplayed, false, sb);

                                if (chromeProcess.Length > 0)
                                {
                                    //count how many occurrences of the product as extracted previously!
                                    int countProduct = System.Text.RegularExpressions.Regex.Matches(pageSource, SplitText[0]).Count;

                                    IntPtr handle = chromeProcess[0].MainWindowHandle;
                                    SetForegroundWindow(handle);

                                    //ctrl+f then search product name!
                                    SendKeys.SendWait("^f");
                                    Thread.Sleep(50);

                                    SendKeys.SendWait(SplitText[0]);

                                    while (countProduct > 0)
                                    {
                                        SendKeys.SendWait("{ENTER}");

                                        CaptureScreenshot(SplitText[0] + " img " + countProduct, screenshotDriver, "GrabMobile_");
                                        Thread.Sleep(50);

                                        countProduct--;
                                    }
                                }
                                logMessage.Text = "Product found: " + SplitText[0];
                            }
                        }
                        catch (NoSuchElementException ex)
                        {
                            productName.Text = GlobalVariables.notFoundProduct;
                            imageName.Text = "***";
                            logMessage.Text = "Error: " + ex.Message;

                            CreateLogReportWithView(GlobalVariables.notFoundProduct, false, false, sb);
                        }
                        catch (Exception ex)
                        {
                            logMessage.Text = "Error: " + ex.Message;
                        }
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

                        if (SplitText.Length == 2 || SplitText.Length == 3)
                        {
                            //will move to next grab store if current link is not equal with the queued store!
                            if (!driver.Url.Contains(SplitText[0]))
                            {
                                driver.Navigate().GoToUrl(GlobalVariables.GrabWebLink + "/" + SplitText[0]);
                                Thread.Sleep(GlobalVariables.threadSleepWebSimulator);
                            }

                            GlobalVariables.notFoundProduct = SplitText[1];

                            IWebElement element = driver.FindElement(By.XPath("//p[contains(text(), '" + SplitText[1] + "')]"));

                            string pageSource = driver.FindElement(By.TagName("body")).Text;

                            bool isDisplayed = element.Displayed;

                            if (isDisplayed)
                            {
                                CreateLogReportWithView(SplitText[1], isDisplayed, false, sb);

                                if (chromeProcess.Length > 0)
                                {
                                    //count how many occurrences of the product as extracted previously!
                                    int countProduct = System.Text.RegularExpressions.Regex.Matches(pageSource, SplitText[1]).Count;

                                    IntPtr handle = chromeProcess[0].MainWindowHandle;
                                    SetForegroundWindow(handle);

                                    //ctrl+f then search product name!
                                    SendKeys.SendWait("^f");
                                    Thread.Sleep(50);

                                    SendKeys.SendWait(SplitText[1]);

                                    if (SplitText.Length == 3)
                                    {
                                        MessageBox.Show("length 3");

                                        string xpathProduct = $"//div[text()='{SplitText[1]}']/ancestor::div[@class='quickAddButton']//";

                                        //*[@id="For You_undefined"]/div/div[1]/div/div[2]/div[3]/div[2]/div[2]/div
                                        //*[@id="For You_undefined"]/div/div[3]/div/div[2]/div[3]/div[2]/div[2]/div

                                        //string pageContainer = driver.FindElement(By.ClassName("Container___3hdF4")).Text;
                                        //int countChoice = System.Text.RegularExpressions.Regex.Matches(pageContainer, SplitText[2]).Count;                                        

                                        //SendKeys.SendWait("^f");
                                        //Thread.Sleep(500);

                                        //SendKeys.SendWait(SplitText[2]);

                                        //while (countChoice > 0)
                                        //{
                                        //    SendKeys.SendWait("{ENTER}");
                                        //    CaptureScreenshot(SplitText[1] + " imgChoice " + countChoice, screenshotDriver, "GrabWebEmulator_");
                                        //    Thread.Sleep(500);

                                        //    countChoice--;
                                        //}
                                        MessageBox.Show("clicking add button.");
                                                                                
                                    }

                                    while (countProduct > 0)
                                    {
                                        SendKeys.SendWait("{ENTER}");

                                        CaptureScreenshot(SplitText[1] + " img " + countProduct, screenshotDriver, "GrabWeb_");
                                        Thread.Sleep(900);

                                        countProduct--;
                                    }
                                    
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
                        imageName.Text = "***";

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
        
        void RunPandaWebSimulator(ChromeOptions options, string[] SplitText) {
            using (IWebDriver driver = new ChromeDriver(options))
            {
                driver.Navigate().GoToUrl(GlobalVariables.FoodPandaWebLink);
                driver.Manage().Window.Maximize();

                Thread.Sleep(GlobalVariables.threadSleepMobileSimulator);

                StringBuilder sb = new System.Text.StringBuilder();

                storeName.Text = "Panda Simulation Store";

                Process[] chromeProcess = Process.GetProcessesByName("chrome");
                ITakesScreenshot screenshotDriver = driver as ITakesScreenshot;

                foreach (string line in File.ReadLines(GlobalVariables.PandaWebLinkFilePath))
                {
                    try
                    {
                        SplitText = line.Split('\t');

                        GlobalVariables.notFoundProduct = SplitText[0];

                        //search for specific product name based on div tag!
                        IWebElement element = driver.FindElement(By.XPath("//span[contains(text(), '" + SplitText[0] + "')]"));

                        //extract all content from page for counting of product names later!
                        string pageSource = driver.FindElement(By.TagName("body")).Text;

                        bool isDisplayed = element.Displayed;

                        productName.Text = SplitText[0];
                        if (isDisplayed)
                        {
                            CreateLogReportWithView(SplitText[0], isDisplayed, false, sb);

                            if (chromeProcess.Length > 0)
                            {
                                //count how many occurrences of the product as extracted previously!
                                int countProduct = System.Text.RegularExpressions.Regex.Matches(pageSource, SplitText[0]).Count;

                                IntPtr handle = chromeProcess[0].MainWindowHandle;
                                SetForegroundWindow(handle);

                                //ctrl+f then search product name!
                                SendKeys.SendWait("^f");
                                Thread.Sleep(50);

                                SendKeys.SendWait(SplitText[0]);

                                while (countProduct > 0)
                                {
                                    SendKeys.SendWait("{ENTER}");

                                    CaptureScreenshot(SplitText[0] + " img " + countProduct, screenshotDriver, "PandaWeb_");
                                    Thread.Sleep(900);

                                    countProduct--;
                                }
                            }
                            logMessage.Text = "Product found: " + SplitText[0];
                        }
                    }
                    catch (NoSuchElementException ex)
                    {
                        productName.Text = GlobalVariables.notFoundProduct;
                        imageName.Text = "***";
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
            string pattern = "[<>:\"/\\|?*]";

            //string completeImageName = emulatorType + fileName.Replace(pattern, " ") + ".png";
            string completeImageName = emulatorType + Regex.Replace(fileName, pattern, " ") + ".png";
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
        public static string GrabMobileSimClassName = ConfigurationManager.AppSettings["GrabMobileSimClassName"];        
        public static string GrabWebClassName = ConfigurationManager.AppSettings["GrabWebClassName"];
        public static string FoodPandaWebLink = ConfigurationManager.AppSettings["FoodPandaWebLink"];
        public static string PandaWebLinkFilePath = ConfigurationManager.AppSettings["PandaWebLinkFilePath"];
        public static string tempPath = Path.GetTempPath();
        public static string notFoundProduct = "";

        public static int threadSleepMobileSimulator = int.Parse(ConfigurationManager.AppSettings["threadSleepMobileSimulator"]);
        public static int threadSleepWebSimulator = int.Parse(ConfigurationManager.AppSettings["threadSleepWebSimulator"]);
        public static int threadSleepWebProductSearch = int.Parse(ConfigurationManager.AppSettings["threadSleepWebProductSearch"]);

        public static bool useGrabMobileSimulator = bool.Parse(ConfigurationManager.AppSettings["useGrabMobileSimulator"]);
        public static bool usePandaWebSimulator = bool.Parse(ConfigurationManager.AppSettings["usePandaWebSimulator"]);
        public static bool deleteProfileOnLoad = bool.Parse(ConfigurationManager.AppSettings["DeleteProfileOnLoad"]);      
    }        
    }
