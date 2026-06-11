using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;

namespace UILibrary.Pages
{
    public class SearchPage : BasePage
    {
        //<h3 class="ytLockupMetadataViewModelHeadingReset" title="Docker and Kubernetes Tutorial for Beginners"><a href = "/watch?v=jPdIRX6q4jA&amp;list=PLy7NrYWoggjwPggqtFsI_zMAwvG0SqYCb&amp;pp=0gcJCUUDOCosWNin" class="ytLockupMetadataViewModelTitle" aria-haspopup="false" style=""><span class="ytAttributedStringHost ytAttributedStringWhiteSpacePreWrap" dir="auto" role="text" style="">Docker and Kubernetes Tutorial for Beginners</span></a></h3>
        private By _videoTitleByElement = By.CssSelector("h3.ytLockupMetadataViewModelHeadingReset span");

        public SearchPage(IWebDriver driver) : base(driver)
        {
        }

        public VideoPage OpenVideo(string videoName)
        {
            action.WaitForElement(_videoTitleByElement);
            action.Sleep(2000);

            int maxAttempts = 10;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                var matchedVideo = action.FindMatchingElementFromElements(_videoTitleByElement, videoName);

                if (matchedVideo != null)
                {
                    Console.WriteLine($"Found video: '{matchedVideo.Text}'");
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