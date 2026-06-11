using OpenQA.Selenium;

namespace UILibrary.Drivers
{
    public interface IDriverFactory
    {
        IWebDriver CreateDriver(Browser browser);
        void CloseDriver(IWebDriver driver);
    }
}
