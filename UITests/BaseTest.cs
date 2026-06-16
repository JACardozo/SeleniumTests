using NUnit.Framework;
using NUnit.Framework.Internal.Execution;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;
using UILibrary.Components;
using UILibrary.Drivers;
using UILibrary.Pages;
using UILibrary.Pages.Panel;

namespace UITests
{
    public class BaseTest
    {
        internal delegate void TestWork();
        protected IWebDriver driver;
        private IDriverFactory driverFactory;
        protected HomePage homePage;
        protected VideoPage videoPage;
        protected ShortsPage shortsPage;
        protected SearchPage searchPage;

        internal void LoadDriverAndTest(TestWork testWork)
        {
            // start driver or conditions before test
            driverFactory = new DriverFactory();
            driver = driverFactory.CreateDriver(Browser.Chrome);
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://www.youtube.com/");
            homePage = new HomePage(driver);

            try
            {
                // Test flow
                testWork();
            }
            finally
            {
                //Close Driver after test
                driverFactory.CloseDriver(driver);
            }
        }
        
        protected Dictionary<string, int> GoToVideoPageAndGetTitleAndViews(string videoName)
        {
            videoPage = GoToVideo(videoName);
            return GetTitleAndViews(videoPage);
        }

        protected VideoPage GoToVideo(string videoName) => homePage.TypeWordInSearchField(videoName).OpenVideo(videoName);

        protected Dictionary<string, int> GetTitleAndViews(VideoPage videoPage) => videoPage.GetTitleAndViews();

        protected string GoToReportingPage() => homePage.GoToReportingPage().GetReportingLabel();
        protected bool IsNavigateToShortsPage() => homePage.GoToShorts().IsShortsPage();

        protected int GetCountFromSearchPage(string videoName)
        {
            searchPage = homePage.TypeWordInSearchField(videoName);
            return searchPage.GetResultCount();
        }

        protected bool IsLikeButtonVisibleInVideoPage(string videoName)
        {
            videoPage = GoToVideo(videoName);
            return videoPage.IsLikeButtonVisible();
        }
    }
}
