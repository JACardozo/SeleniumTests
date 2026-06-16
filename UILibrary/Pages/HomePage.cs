using OpenQA.Selenium;
using UILibrary.Pages.Panel;

namespace UILibrary.Pages
{
    public class HomePage : BasePage
    {
        public HomePage(IWebDriver driver) : base(driver) { }

        public SearchPage TypeWordInSearchField(string videoName) => headerComponent.TypeWordInSearchField(videoName);
        public ReportingPage GoToReportingPage() => leftPanelComponent.GoToReportingPage();
        public ShortsPage GoToShorts() => leftPanelComponent.GoToShorts();
        public HomePage GoToHome() => leftPanelComponent.GoToHome();
    }
}
