using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ReqnrollMSTestAutomationFramework.Pages
{
    public sealed class FlightModulePage
    {
        private IWebDriver driver;
        public FlightModulePage(IWebDriver driver)
        {
            this.driver = driver;
        }
        public string getTitle()
        {
            return driver.Title;
        }

    }

}
