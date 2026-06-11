using OpenQA.Selenium;
using UILibrary.Components;
using UILibrary.Drivers;

namespace UILibrary.Pages
{
    public class BasePage
    {
        protected IWebDriver driver;
        protected HeaderComponent headerComponent;
        protected WebDriverAction action;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            headerComponent = new HeaderComponent(driver);
            action = new WebDriverAction(driver);
        }
    }
}
