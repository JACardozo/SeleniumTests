using NUnit.Framework;
using System;
using System.Collections.Generic;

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
                // Handle here the test flow
                Dictionary<string, int> titleAndViews = GoToVideo(videoName);
                // Assertions to validate test
                Assert.That(titleAndViews, Is.Not.Null);
                Assert.That(titleAndViews, Is.Not.Empty);
                Assert.That(titleAndViews.ContainsKey(videoName), Is.True);
            });
        }


    }
}