using OpenQA.Selenium;
using UILibrary.Drivers;
using UILibrary.Pages;

namespace UILibrary.Components
{
    public class HeaderComponent
    {
        private IWebDriver driver;
        private WebDriverAction action;
        private By SearchFieldByElement = By.CssSelector(".ytSearchboxComponentInputBox input");

        public HeaderComponent(IWebDriver driver)
        {
            this.driver = driver;
            action = new WebDriverAction(driver);
        }

        public SearchPage TypeWordInSearchField(string videoName)
        {
            action.Type(SearchFieldByElement, videoName);
            action.Submit(SearchFieldByElement);
            return new SearchPage(driver);
        }
    }
}
