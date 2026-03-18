using ReqnrollMSTestAutomationFramework.Support;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollMSTestAutomationFramework.Pages
{
    public class HomePage
    {
        private readonly IWebDriver driver;
        private SeleniumWrappers seleniumWrappers;

        public HomePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        By Features = By.XPath("//div[@class='relative group']//span[contains(text(), 'Features')]");
        By FlightModuleLink = By.LinkText("Flight Module");
        By HotelModuleLink = By.LinkText("Hotel Module");

        public FlightModulePage NavigateFlightModule()
        {
            seleniumWrappers = new SeleniumWrappers(driver);
            seleniumWrappers.MoveToElement(Features);
           seleniumWrappers.Click(FlightModuleLink);
            return new FlightModulePage(driver);

        }
        public HotelModulePage NavigateToHotelModule()
        {   seleniumWrappers = new SeleniumWrappers(driver);
            seleniumWrappers.MoveToElement(Features);
            seleniumWrappers.Click(HotelModuleLink);
            return new HotelModulePage(driver);
        }
    }
}
