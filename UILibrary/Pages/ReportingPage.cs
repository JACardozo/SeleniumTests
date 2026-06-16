using OpenQA.Selenium;

namespace UILibrary.Pages
{
    public class ReportingPage : BasePage
    {
        public ReportingPage(IWebDriver driver) : base(driver) { }

        public string GetReportingLabel()
        {
            return leftPanelComponent.GetReportingButtonLabel();
        }
    }
}
