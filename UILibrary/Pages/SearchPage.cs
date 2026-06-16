using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;

namespace UILibrary.Pages
{
    public class SearchPage : BasePage
    {
        private By _videoTitleByElement = By.CssSelector("h3.ytLockupMetadataViewModelHeadingReset span");

        public SearchPage(IWebDriver driver) : base(driver)
        {
        }

        public int GetResultCount() => action.GetElements(_videoTitleByElement).Count;

        public VideoPage OpenVideo(string videoName)
        {
            action.WaitForElement(_videoTitleByElement);
            action.Sleep(2000);

            int maxAttempts = 20;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                var videos = action.GetElements(_videoTitleByElement);
                var matchedVideo = videos.Find(v => v.Text.Trim().Equals(videoName, StringComparison.OrdinalIgnoreCase));

                if (matchedVideo != null)
                {
                    Console.WriteLine($"Found video: '{matchedVideo.Text}'");
                    action.ScrollToElement(matchedVideo);
                    matchedVideo.Click();
                    return new VideoPage(driver);
                }

                action.ScrollDown(500);
                action.Sleep(1000);
                attempts++;
            }

            throw new Exception($"Video '{videoName}' not found after {maxAttempts} scroll attempts");
        }



    }
}