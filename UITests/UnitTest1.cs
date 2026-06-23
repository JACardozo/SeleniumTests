using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using System.Collections.Generic;

namespace UITests
{
    [AllureNUnit]
    [AllureSuite("YouTube UI Tests")]
    public class Tests : BaseTest
    {
        [Test]
        [AllureFeature("Search")]
        [AllureDescription("Validates that searching for a video returns a title and views")]
        public void TestSearchField()
        {
            LoadDriverAndTest(() =>
            {
                string videoName = "Docker tutorial in Hindi";
                Dictionary<string, int> titleAndViews = GoToVideoPageAndGetTitleAndViews(videoName);
                Assert.That(titleAndViews, Is.Not.Null);
                Assert.That(titleAndViews, Is.Not.Empty);
            });
        }

        [Test]
        [AllureFeature("Navigation")]
        [AllureDescription("Validates navigation to the Report History page")]
        public void TestGoReportingPage()
        {
            LoadDriverAndTest(() =>
            {
                string result = GoToReportingPage();
                Assert.That(result, Is.EqualTo("Report history"));
            });
        }

        [Test]
        [AllureFeature("Navigation")]
        [AllureDescription("Validates navigation to the Shorts page via the left panel")]
        public void TestNavigateToShorts()
        {
            LoadDriverAndTest(() =>
            {
                bool isShortsPage = IsNavigateToShortsPage();
                Assert.That(isShortsPage, Is.True);
            });
        }

        [Test]
        [AllureFeature("Video")]
        [AllureDescription("Validates that the Like button is visible on the video page")]
        public void TestVideoHasLikeButton()
        {
            LoadDriverAndTest(() =>
            {
                string videoName = "Docker tutorial in Hindi";
                bool isLikeButtonVisible = IsLikeButtonVisibleInVideoPage(videoName);
                Assert.That(isLikeButtonVisible, Is.True);
            });
        }

        [Test]
        [AllureFeature("Search")]
        [AllureDescription("Validates that the search functionality returns results")]
        public void TestSearchReturnsResults()
        {
            LoadDriverAndTest(() =>
            {
                int resultCount = GetCountFromSearchPage("C# tutorial");
                Assert.That(resultCount, Is.GreaterThan(0));
            });
        }
    }
}