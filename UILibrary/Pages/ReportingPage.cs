using OpenQA.Selenium;
using System;
using UILibrary.Drivers;
using UILibrary.Pages;
using UILibrary.Pages.Panel;

namespace UILibrary.Pages
{
    public class ReportingPage : BasePage
    {
        private By pageTitleLocator = By.CssSelector("ytd-guide-renderer a.yt-simple-endpoint[href='/reporthistory'] yt-formatted-string.title");

        public ReportingPage(IWebDriver driver) : base(driver) { }

        public string GetReportingLabel()
        {
            return action.WaitForNonEmptyText(pageTitleLocator);
        }
    }
}
