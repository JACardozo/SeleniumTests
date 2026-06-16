using OpenQA.Selenium;
using UILibrary.Pages;

namespace UILibrary.Components
{
    public class HeaderComponent : BaseComponent
    {
        private By SearchFieldByElement = By.CssSelector(".ytSearchboxComponentInputBox input");

        public HeaderComponent(IWebDriver driver) : base(driver) { }

        public SearchPage TypeWordInSearchField(string videoName)
        {
            action.Type(SearchFieldByElement, videoName);
            action.Submit(SearchFieldByElement);
            return new SearchPage(driver);
        }
    }
}
