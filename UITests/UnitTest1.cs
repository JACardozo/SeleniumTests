using NUnit.Framework;
using System;
using System.Collections.Generic;
using UILibrary.Pages;

namespace UITests
{
    public class Tests : BaseTest
    {
        [Test]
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
        public void TestGoReportingPage()
        {
            LoadDriverAndTest(() =>
            {
                string result = GoToReportingPage();
                Assert.That(result, Is.EqualTo("Report history"));
            });
        }

        [Test]
        public void TestNavigateToShorts()
        {
            LoadDriverAndTest(() =>
            {
                bool isShortsPage = IsNavigateToShortsPage();
                Assert.That(isShortsPage, Is.True);
            });
        }

        [Test]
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