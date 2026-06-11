using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace UILibrary.Pages
{
    public class HomePage : BasePage
    {

        public HomePage(IWebDriver driver) : base(driver) { }

        public SearchPage TypeWordInSearchField(string videoName)
        {
            return headerComponent.TypeWordInSearchField(videoName);
        }
    }
}
