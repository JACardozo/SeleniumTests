using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace UILibrary.Drivers
{
    public class WebDriverAction
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public WebDriverAction(IWebDriver driver, int waitSeconds = 20)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(waitSeconds));
        }

        public void Click(By locator)
        {
            wait.Until(d => d.FindElement(locator)).Click();
        }

        public void ClickOn(IWebElement webElement)
        {
            webElement.Click();
        }

        public void Type(By locator, string text)
        {
            IWebElement element = wait.Until(d => d.FindElement(locator));
            element.Clear();
            element.SendKeys(text);
        }

        public void ScrollDown(int pixels = 500)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript($"window.scrollBy(0, {pixels});");
        }

        public void ScrollToElement(IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", element);
            Thread.Sleep(500);
        }

        public List<IWebElement> GetElements(By locator)
        {
            return driver.FindElements(locator).ToList();
        }

        public IWebElement WaitForElement(By locator)
        {
            return wait.Until(d => d.FindElement(locator));
        }

        public string WaitForNonEmptyText(By locator)
        {
            return wait.Until(d =>
            {
                var el = d.FindElement(locator);
                var text = el.Text?.Trim();
                return !string.IsNullOrEmpty(text) ? text : null;
            });
        }

        public bool WaitForUrlToContain(string urlPart)
        {
            return wait.Until(d => d.Url.Contains(urlPart, StringComparison.OrdinalIgnoreCase));
        }

        public void Sleep(int milliseconds = 1000)
        {
            Thread.Sleep(milliseconds);
        }

        public void Submit(By locator)
        {
            wait.Until(d => d.FindElement(locator)).Submit();
        }

        public string GetText(By locator)
        {
            return wait.Until(d => d.FindElement(locator)).Text;
        }
    }
}
