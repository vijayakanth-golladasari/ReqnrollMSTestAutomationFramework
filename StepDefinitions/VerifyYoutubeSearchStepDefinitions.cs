using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

namespace ReqnrollMSTestAutomationFramework.StepDefinitions
{
    [Binding]
    public sealed class VerifyYoutubeSearchStepDefinitions
    {
        private IWebDriver driver;

       public VerifyYoutubeSearchStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
        }


        [Given(@"Open the browser")]
        public void GivenOpenTheBrowser()
        {
         //   driver = new ChromeDriver();
         //   driver.Manage().Window.Maximize();
        }

        [When(@"Enter the URL")]
        public void WhenEnterTheURL()
        {
            driver.Url = "https://www.youtube.com/";
            Thread.Sleep(3000);
            
        }

        [Then(@"Search for the VJ Motivations")]
        public void ThenSearchForTheVJMotivations()
        {
            driver.FindElement(By.XPath("//*[@name='search_query']")).SendKeys("@VJ Motivations");
            driver.FindElement(By.XPath("//*[@name='search_query']")).SendKeys(Keys.Enter);
            Thread.Sleep(5000);
          //  driver.Quit();
        }

    }
}