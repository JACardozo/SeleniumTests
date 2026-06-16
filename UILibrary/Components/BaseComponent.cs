using OpenQA.Selenium;
using UILibrary.Drivers;

namespace UILibrary.Components
{
    public abstract class BaseComponent
    {
        protected IWebDriver driver;
        protected WebDriverAction action;

        protected BaseComponent(IWebDriver driver)
        {
            this.driver = driver;
            action = new WebDriverAction(driver);
        }
    }
}