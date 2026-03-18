using OpenQA.Selenium;

namespace ReqnrollMSTestAutomationFramework.Pages
{
    public class HotelModulePage
    {
        private readonly IWebDriver driver;

        public HotelModulePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public string getTitle()
        {
            return driver.Title;
        }
    }
}
