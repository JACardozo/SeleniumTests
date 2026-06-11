using NUnit.Framework;
using NUnit.Framework.Internal.Execution;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;
using UILibrary.Drivers;
using UILibrary.Pages;

namespace UITests
{
    public class BaseTest
    {
        internal delegate void TestWork();
        protected IWebDriver driver;
        private IDriverFactory driverFactory;
        protected HomePage homePage;
        protected SearchPage searchPage;
        protected VideoPage videoPage;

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

        protected Dictionary<string, int> GoToVideo(string videoName)
        {
            videoPage = homePage.TypeWordInSearchField(videoName)
                                 .OpenVideo(videoName);

            return videoPage.GetTitleAndViews();
        }

        
    }
}
