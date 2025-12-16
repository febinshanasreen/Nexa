using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumFramework.Reporting;

namespace SeleniumFramework.Base
{
    public class BaseTest
    {
        protected IWebDriver Driver => DriverManager.GetDriver();

        [SetUp]
        public void Setup()
        {
            ReportManager.CreateTest(TestContext.CurrentContext.Test.Name);
            Driver.Navigate().GoToUrl("https://parabank.parasoft.com");
        }

        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;

            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                string screenshotPath = TakeScreenshot(TestContext.CurrentContext.Test.Name);
                ReportManager.GetTest().AddScreenCaptureFromPath(screenshotPath);
            }

            DriverManager.QuitDriver();
        }

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            ReportManager.Flush();
        }

        private string TakeScreenshot(string testName)

        {       
        string projectRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.FullName;

        string folder = Path.Combine(projectRoot, "Screenshots");
        Directory.CreateDirectory(folder);

        string filePath = Path.Combine(folder, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

        Screenshot ss = ((ITakesScreenshot)Driver).GetScreenshot();
        ss.SaveAsFile(filePath);

        return filePath;

        }
    }
}
