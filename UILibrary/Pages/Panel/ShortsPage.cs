using OpenQA.Selenium;

namespace UILibrary.Pages.Panel
{
    public class ShortsPage : BasePage
    {
        public ShortsPage(IWebDriver driver) : base(driver) { }

        public bool IsShortsPage() => action.WaitForUrlToContain("/shorts");
    }
}