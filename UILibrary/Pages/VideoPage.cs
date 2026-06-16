using OpenQA.Selenium;
using System;
using System.Collections.Generic;

namespace UILibrary.Pages
{
    public class VideoPage : BasePage
    {
        //private IWebDriver driver;
        private By titleLocator = By.CssSelector("div#title h1 yt-formatted-string");
        private By viewsLocator = By.CssSelector("yt-formatted-string#info span:first-child");
        private By videoLikebutton = By.CssSelector("#top-row #actions .ytLikeButtonViewModelHost .ytSpecButtonShapeNextHost");

        public VideoPage(IWebDriver driver) : base(driver){ }

        public Dictionary<string, int> GetTitleAndViews()
        {
            var titleText = action.WaitForNonEmptyText(titleLocator);
            var viewsText = action.GetText(viewsLocator);

            Console.WriteLine($"Title: '{titleText}'");
            Console.WriteLine($"Views: '{viewsText}'");

            return new Dictionary<string, int>
            {
                { titleText, ParseViews(viewsText) }
            };
        }

        public bool IsLikeButtonVisible() => action.WaitForElement(videoLikebutton).Displayed;
        

        private int ParseViews(string viewsText)
        {
            // handles "450 K visualizaciones" or "1.2M views"
            viewsText = viewsText.ToLower()
                .Replace("visualizaciones", "")
                .Replace("views", "")
                .Replace("\u00a0", "")   // handles &nbsp;
                .Replace(" ", "")
                .Trim();

            if (viewsText.EndsWith("m"))
                return (int)(float.Parse(viewsText.Replace("m", "")) * 1_000_000);
            if (viewsText.EndsWith("k"))
                return (int)(float.Parse(viewsText.Replace("k", "")) * 1_000);

            return int.TryParse(viewsText, out int v) ? v : 0;
        }
    }
}