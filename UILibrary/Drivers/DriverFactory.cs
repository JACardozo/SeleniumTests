using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace UILibrary.Drivers
{
    public class DriverFactory : IDriverFactory
    {
        public IWebDriver CreateDriver(Browser browser)
        {
            IWebDriver driver;
            switch (browser)
            {
                case Browser.Chrome:
                default:
                    driver = BuildChrome();
                    break;
            }
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);

            return driver;
        }

        public void CloseDriver(IWebDriver driver)
        {
            driver?.Quit();
            driver?.Dispose();
        }

        private IWebDriver BuildChrome()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            return new ChromeDriver(options);
        }
    }
}
