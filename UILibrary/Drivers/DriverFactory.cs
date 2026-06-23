using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace UILibrary.Drivers
{
    public class DriverFactory : IDriverFactory
    {
        public IWebDriver CreateDriver(Browser browser)
        {
            switch (browser)
            {
                case Browser.Chrome:
                default:
                    return BuildChrome();
            }
        }

        public void CloseDriver(IWebDriver driver)
        {
            driver?.Quit();
            driver?.Dispose();
        }

        private IWebDriver BuildChrome()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-extensions");
            options.AddArgument("--disable-popup-blocking");
            options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            return new ChromeDriver(options);
        }
    }
}
