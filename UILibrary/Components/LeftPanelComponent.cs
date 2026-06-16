using OpenQA.Selenium;
using System;
using UILibrary.Pages;
using UILibrary.Pages.Panel;

namespace UILibrary.Components
{
    public class LeftPanelComponent : BaseComponent
    {
        private By leftPanelItemsLocator = By.Id("endpoint");

        public LeftPanelComponent(IWebDriver driver) : base(driver) { }

        private IWebElement GetItemByTitle(string title)
        {
            return action.GetElements(leftPanelItemsLocator)
                .Find(e => e.GetAttribute("title").Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        private IWebElement GetReportingButton() => GetItemByTitle("Report History");
        private IWebElement GetHomeButton() => GetItemByTitle("Home");
        private IWebElement GetShortsButton() => GetItemByTitle("Shorts");

        private TPage NavigateTo<TPage>(IWebElement button, Func<IWebDriver, TPage> pageFactory)
        {
            action.ClickOn(button);
            return pageFactory(driver);
        }

        public string GetReportingButtonLabel()
        {
            IWebElement button = GetReportingButton();
            return button != null ? button.Text : string.Empty;
        }

        public ReportingPage GoToReportingPage() => NavigateTo(GetReportingButton(), d => new ReportingPage(d));
        public HomePage GoToHome() => NavigateTo(GetHomeButton(), d => new HomePage(d));
        public ShortsPage GoToShorts() => NavigateTo(GetShortsButton(), d => new ShortsPage(d));
    }
}