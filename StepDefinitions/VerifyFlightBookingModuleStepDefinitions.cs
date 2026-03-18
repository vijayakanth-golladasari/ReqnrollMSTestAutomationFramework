using OpenQA.Selenium;
using ReqnrollMSTestAutomationFramework.Pages;
using ReqnrollMSTestAutomationFramework.Support;

namespace ReqnrollMSTestAutomationFramework.StepDefinitions
{
    [Binding]
    public sealed class VerifyFlightBookingModuleStepDefinitions
    {
        private IWebDriver driver;
        HomePage homePage;
        FlightModulePage flightModulePage;
        HotelModulePage hotelModulePage;

        public VerifyFlightBookingModuleStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
        }


        [Given("Launch phptravels application")]
        public void GivenLaunchPhptravelsApplication()
        {

            driver.Url = ConfigReader.PHPUrl;
            //Thread.Sleep(4000);
        }

        [When("Navigate to the flight booking module")]
        public void WhenNavigateToTheFlightBookingModule()
        {
            homePage = new HomePage(driver);
           
            flightModulePage = homePage.NavigateFlightModule();
        }
        [Then("Verify the flight booking module is displayed")]
        public void ThenVerifyTheFlightBookingModuleIsDisplayed()
        {
            var Title=flightModulePage.getTitle();
            Assert.AreEqual("Open-Source Flight Booking PHP Script & GDS API | PHPTRAVEL", Title);
        }
        [When("Navigate to the Hotel booking module")]
        public void WhenNavigateToTheHotelBookingModule()
        { homePage = new HomePage(driver);
            hotelModulePage = homePage.NavigateToHotelModule();
        }
        [Then("Verify the Hotel booking module is displayed")]
        public void ThenVerifyTheHotelBookingModuleIsDisplayed()
        {
            var Title = hotelModulePage.getTitle();
            Assert.AreEqual("Features of Hotel Reservation System PHPTRAVELS Hotel Module", Title);
        }


    }
}
