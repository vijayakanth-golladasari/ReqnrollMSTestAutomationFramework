using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using OpenQA.Selenium;
using System;
using System.IO;

namespace ReqnrollMSTestAutomationFramework.Support
{
    public static class ExtentReport
    {
        public static ExtentReports ExtentReports { get; private set; }
        public static ExtentTest Feature { get; private set; }
        public static ExtentTest Scenario { get; private set; }

        private static readonly string dir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string reportPath = Path.Combine(
            dir.Replace("bin\\Debug\\net8.0", "TestResults"), "ExtentReport.html");
        public static void Init()
        {
            var sparkReporter = new ExtentSparkReporter(reportPath);
            sparkReporter.Config.ReportName = "Automation Status Report";
            sparkReporter.Config.DocumentTitle = "Automation Status Report";
            sparkReporter.Config.Theme = Theme.Standard;

            ExtentReports = new ExtentReports();
            ExtentReports.AttachReporter(sparkReporter);

            ExtentReports.AddSystemInfo("Application", "Youtube");
            ExtentReports.AddSystemInfo("Browser", "Chrome");
            ExtentReports.AddSystemInfo("OS", Environment.OSVersion.ToString());
        }


        public static void TearDown() => ExtentReports.Flush();

        public static void CreateFeature(string featureName) =>
            Feature = ExtentReports.CreateTest<Feature>(featureName);

        public static void CreateScenario(string scenarioName) =>
            Scenario = Feature.CreateNode<Scenario>(scenarioName);

        public static string AddScreenshot(IWebDriver driver, ScenarioContext scenarioContext)
        {
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            string screenshotsDir = Path.Combine(dir.Replace("bin\\Debug\\net8.0", "TestResults"), "Screenshots");
            Directory.CreateDirectory(screenshotsDir);

            string screenshotLocation = Path.Combine(screenshotsDir, $"{scenarioContext.ScenarioInfo.Title}.png");
            screenshot.SaveAsFile(screenshotLocation);

            Scenario?.AddScreenCaptureFromPath(screenshotLocation);
            return screenshotLocation;
        }
    }
}