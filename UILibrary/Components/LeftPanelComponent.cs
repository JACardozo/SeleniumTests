using OpenQA.Selenium;
using System;
using UILibrary.Drivers;
using UILibrary.Pages;
using UILibrary.Pages.Panel;

namespace UILibrary.Components
{
    public class LeftPanelComponent : BaseComponent
    {
        public LeftPanelComponent(IWebDriver driver) : base(driver) { }

        private IWebElement GetItemByTitle(string title)
        {
            By locator = By.CssSelector($"ytd-guide-renderer a.yt-simple-endpoint[title='{title}']");
            return action.WaitForElement(locator);
        }

        private IWebElement GetItemByHref(string href)
        {
            By locator = By.CssSelector($"ytd-guide-renderer a.yt-simple-endpoint[href='{href}']");
            return action.WaitForElement(locator);
        }

        private IWebElement GetReportingButton() => GetItemByHref("/reporthistory");
        private IWebElement GetHomeButton() => GetItemByHref("/");
        private IWebElement GetShortsButton() => GetItemByTitle("Shorts");

        private TPage NavigateTo<TPage>(IWebElement button, Func<IWebDriver, TPage> pageFactory)
        {
            action.ClickOn(button);
            return pageFactory(driver);
        }

        public ReportingPage GoToReportingPage() => NavigateTo(GetReportingButton(), d => new ReportingPage(d));
        public HomePage GoToHome() => NavigateTo(GetHomeButton(), d => new HomePage(d));
        public ShortsPage GoToShorts() => NavigateTo(GetShortsButton(), d => new ShortsPage(d));
    }
}