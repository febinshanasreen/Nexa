using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace SeleniumFramework.Reporting
{
    public static class ReportManager
    {
        private static ExtentReports? extent;
        private static ExtentTest? test;

        private static readonly string reportPath;
        private static readonly string reportDirectory;

        // Static constructor to initialize paths ONLY once
        static ReportManager()
        {
            string projectRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.FullName;

            reportDirectory = Path.Combine(projectRoot, "Reports");
            Directory.CreateDirectory(reportDirectory);

            reportPath = Path.Combine(reportDirectory, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");

            Console.WriteLine("📌 REPORT WILL BE CREATED AT: " + reportPath);
        }


        public static ExtentReports GetExtent()
        {
            if (extent == null)
            {
                var sparkReporter = new ExtentSparkReporter(reportPath);


                extent = new ExtentReports();
                extent.AttachReporter(sparkReporter);

                extent.AddSystemInfo("Project", "SeleniumFramework");
                extent.AddSystemInfo("Tester", "Nasreen");
                extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            }
            return extent;
        }


        public static ExtentTest CreateTest(string testName)
        {
            test = GetExtent().CreateTest(testName);
            return test;
        }


        public static ExtentTest GetTest()
        {
            return test!;
        }


        public static void Flush()
        {
            if (extent != null)
            {
                Console.WriteLine("📌 FLUSHING REPORT → " + reportPath);
                extent.Flush();
            }
        }
    }
}
