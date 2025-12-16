using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace SeleniumFramework.Base
{
    public class DriverManager
    {
        private static IWebDriver? driver; // single instance
        private static readonly object lockObj = new object(); // thread-safety

        // private constructor prevents instantiation
        private DriverManager() { }

        // Public method to get the single instance
        public static IWebDriver GetDriver()
        {
            if (driver == null)
            {
                lock (lockObj) // thread-safe lazy initialization
                {
                    if (driver == null)
                    {
                        driver = new ChromeDriver();
                        driver.Manage().Window.Maximize();
                    }
                }
            }
            return driver;
        }

        // Quit driver
        public static void QuitDriver()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }
    }
}
