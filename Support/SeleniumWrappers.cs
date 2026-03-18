using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace ReqnrollMSTestAutomationFramework.Support
{
    public class SeleniumWrappers
    {
        private readonly IWebDriver driver;
        public readonly Actions actions;
        public SeleniumWrappers(IWebDriver driver)
        {
            this.driver = driver;
            this.actions = new Actions(driver);
        }
        public IWebDriver Driver { get { return driver; } }
        public Actions Actions { get { return actions; } }
        public void MoveToElement(By locator)
        {
            actions.MoveToElement(driver.FindElement(locator)).Perform();
        }
        public void Click(By locator)
        {
            driver.FindElement(locator).Click();
        }
        public string GetTitle()
        {
            return driver.Title;
        }
        public void SendKeys(By locator, string text)
        {
            driver.FindElement(locator).SendKeys(text);
        }
        public void DragAndDrop(By sourceLocator, By targetLocator)
        {
            actions.DragAndDrop(driver.FindElement(sourceLocator), driver.FindElement(targetLocator)).Perform();
        }


    }
}
