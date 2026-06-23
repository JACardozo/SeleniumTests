using Allure.Net.Commons;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;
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
        protected SearchPage searchPage;

        internal void LoadDriverAndTest(TestWork testWork)
        {
            driverFactory = new DriverFactory();
            driver = driverFactory.CreateDriver(Browser.Chrome);
            driver.Navigate().GoToUrl("https://www.youtube.com/");
            homePage = new HomePage(driver);

            try
            {
                testWork();
            }
            catch (Exception ex)
            {
                AttachErrorLog(ex);
                TakeScreenshot();
                throw;
            }
            finally
            {
                driverFactory.CloseDriver(driver);
            }
        }

        private void AttachErrorLog(Exception ex)
        {
            try
            {
                string testName = TestContext.CurrentContext.Test.Name;
                string currentUrl = driver?.Url ?? "URL unavailable";
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                StringBuilder log = new StringBuilder();
                log.AppendLine("=== TEST FAILURE REPORT ===");
                log.AppendLine($"Test Name   : {testName}");
                log.AppendLine($"Timestamp   : {timestamp}");
                log.AppendLine($"Current URL : {currentUrl}");
                log.AppendLine();

                log.AppendLine("=== FAILURE REASON ===");
                log.AppendLine(GetFailureReason(ex));
                log.AppendLine();

                log.AppendLine("=== EXCEPTION DETAILS ===");
                log.AppendLine($"Type    : {ex.GetType().Name}");
                log.AppendLine($"Message : {ex.Message}");
                log.AppendLine();

                if (ex.InnerException != null)
                {
                    log.AppendLine("=== INNER EXCEPTION ===");
                    log.AppendLine($"Type    : {ex.InnerException.GetType().Name}");
                    log.AppendLine($"Message : {ex.InnerException.Message}");
                    log.AppendLine();
                }

                log.AppendLine("=== STACK TRACE ===");
                log.AppendLine(ex.StackTrace);

                AllureApi.AddAttachment("Error Log", "text/plain", Encoding.UTF8.GetBytes(log.ToString()), ".txt");
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"Failed to attach error log: {logEx.Message}");
            }
        }

        private string GetFailureReason(Exception ex)
        {
            Exception cause = ex is WebDriverActionException ? ex.InnerException ?? ex : ex;

            if (cause is NoSuchElementException)
                return $"Element not found in the DOM.\nAction: {ex.Message}\nCause: {cause.Message}";

            if (cause is WebDriverTimeoutException)
                return $"Timed out waiting for element or condition.\nAction: {ex.Message}\nCause: {cause.Message}";

            if (cause is ElementNotInteractableException)
                return $"Element was found but could not be interacted with.\nAction: {ex.Message}\nCause: {cause.Message}";

            if (cause is StaleElementReferenceException)
                return $"Element reference is stale (DOM changed).\nAction: {ex.Message}\nCause: {cause.Message}";

            if (cause is ElementClickInterceptedException)
                return $"Click was intercepted by another element.\nAction: {ex.Message}\nCause: {cause.Message}";

            if (ex is WebDriverActionException)
                return $"Selenium action failed.\nAction: {ex.Message}\nCause: {cause.Message}";

            return $"Unexpected failure: {ex.Message}";
        }

        private void TakeScreenshot()
        {
            try
            {
                if (driver is ITakesScreenshot screenshotDriver)
                {
                    string testName = TestContext.CurrentContext.Test.Name;
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    byte[] screenshot = screenshotDriver.GetScreenshot().AsByteArray;
                    AllureApi.AddAttachment($"Screenshot [{testName}] {timestamp}", "image/png", screenshot, ".png");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to capture screenshot: {ex.Message}");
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
