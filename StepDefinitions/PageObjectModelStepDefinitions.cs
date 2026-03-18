using OpenQA.Selenium;
using ReqnrollMSTestAutomationFramework.Pages;
using ReqnrollMSTestAutomationFramework.Support;
using System.Threading;

namespace ReqnrollMSTestAutomationFramework.StepDefinitions
{
    [Binding]
    public sealed class PageObjectModelStepDefinitions
    {
        private IWebDriver driver;
        SearchPage searchPage;
        ResultPage resultPage;
        ChannelPage channelPage;

       public PageObjectModelStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
        }

        [Given(@"Enter the youtube URL")]
        public void GivenEnterTheYoutubeURL()
        {
            driver.Url = ConfigReader.YouTubeUrl;
            Thread.Sleep(4000);
        }

        [When(@"Search for the VJ_Motivations in youtube")]
        public void WhenSearchForTheVJMotivationsInYoutube()
        {
            searchPage = new SearchPage(driver);

            resultPage = searchPage.searchText("@VJ_Motivations");
            Thread.Sleep(4000);
        }

        [When(@"Navigate to channel")]
        public void WhenNavigateToChannel()
        {
            channelPage = resultPage.clickOnChannel();
            Thread.Sleep(4000);
        }

        [Then(@"Verify title of the page")]
        public void ThenVerifyTitleOfThePage()
        {
            Assert.AreEqual("VJ Motivations - YouTube", channelPage.getTitle());
        }


    }
}