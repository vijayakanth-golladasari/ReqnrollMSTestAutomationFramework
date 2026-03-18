using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using Reqnroll.BoDi;
using ReqnrollMSTestAutomationFramework.Support;
using System;

namespace ReqnrollMSTestAutomationFramework.Hooks
{
    [Binding]
    public sealed class Hooks
    {
        private readonly ScenarioContext scenarioContext;
        private IWebDriver driver;
        private readonly IObjectContainer _container;

        public Hooks(IObjectContainer container,ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
            _container = container;
        }

        [BeforeTestRun]
        public static void BeforeTestRun() => ExtentReport.Init();

        [AfterTestRun]
        public static void AfterTestRun() => ExtentReport.TearDown();

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext) {
            ExtentReport.Init();
            ExtentReport.CreateFeature(featureContext.FeatureInfo.Title); }

        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            driver = ConfigReader.Browser == "Firefox" ? new FirefoxDriver() : new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(ConfigReader.DefaultTimeout);
            _container.RegisterInstanceAs<IWebDriver>(driver);
            ExtentReport.CreateScenario(scenarioContext.ScenarioInfo.Title);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            var driver = _container.Resolve<IWebDriver>();

            driver.Quit();
        }

        [AfterStep]
        public void AfterStep()
        {
            var driver = _container.Resolve<IWebDriver>();  // ✅ resolve here

            string stepType = scenarioContext.CurrentScenarioBlock.ToString();
            string stepName = scenarioContext.StepContext.StepInfo.Text;

            if (scenarioContext.TestError == null)
            {
                if (stepType == "Given") ExtentReport.Scenario.CreateNode<Given>(stepName);
                else if (stepType == "When") ExtentReport.Scenario.CreateNode<When>(stepName);
                else if (stepType == "Then") ExtentReport.Scenario.CreateNode<Then>(stepName);
                else if (stepType == "And") ExtentReport.Scenario.CreateNode<And>(stepName);
            }
            else
            {
                var screenshot = MediaEntityBuilder.CreateScreenCaptureFromPath(
                    ExtentReport.AddScreenshot(driver, scenarioContext)).Build();

                var errorMessage = scenarioContext.TestError.Message;

                if (stepType == "Given") ExtentReport.Scenario.CreateNode<Given>(stepName).Fail(errorMessage, screenshot);
                else if (stepType == "When") ExtentReport.Scenario.CreateNode<When>(stepName).Fail(errorMessage, screenshot);
                else if (stepType == "Then") ExtentReport.Scenario.CreateNode<Then>(stepName).Fail(errorMessage, screenshot);
                else if (stepType == "And") ExtentReport.Scenario.CreateNode<And>(stepName).Fail(errorMessage, screenshot);
            }
        }

    }
}
