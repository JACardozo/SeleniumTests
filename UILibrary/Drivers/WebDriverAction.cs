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
            try
            {
                wait.Until(d => d.FindElement(locator)).Click();
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Failed to click element. Locator: '{locator}'", ex);
            }
        }

        public void ClickOn(IWebElement webElement)
        {
            try
            {
                webElement.Click();
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Failed to click on element: '{webElement?.TagName ?? "unknown"}'", ex);
            }
        }

        public void Type(By locator, string text)
        {
            try
            {
                IWebElement element = wait.Until(d => d.FindElement(locator));
                element.Clear();
                element.SendKeys(text);
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Failed to type '{text}' into element. Locator: '{locator}'", ex);
            }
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

        public List<IWebElement> WaitForElements(By locator)
        {
            try
            {
                return wait.Until(d =>
                {
                    var elements = d.FindElements(locator).ToList();
                    return elements.Count > 0 ? elements : null;
                });
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"No elements found after waiting. Locator: '{locator}'", ex);
            }
        }

        public IWebElement WaitForElement(By locator)
        {
            try
            {
                return wait.Until(d => d.FindElement(locator));
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Element not found after waiting. Locator: '{locator}'", ex);
            }
        }

        public string WaitForNonEmptyText(By locator)
        {
            try
            {
                return wait.Until(d =>
                {
                    var el = d.FindElement(locator);
                    var text = el.Text?.Trim();
                    return !string.IsNullOrEmpty(text) ? text : null;
                });
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Element found but text was empty or element not found. Locator: '{locator}'", ex);
            }
        }

        public bool WaitForUrlToContain(string urlPart)
        {
            try
            {
                return wait.Until(d => d.Url.Contains(urlPart, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"URL did not contain '{urlPart}' after waiting. Current URL: '{driver.Url}'", ex);
            }
        }

        public void Sleep(int milliseconds = 1000)
        {
            Thread.Sleep(milliseconds);
        }

        public void Submit(By locator)
        {
            try
            {
                wait.Until(d => d.FindElement(locator)).Submit();
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Failed to submit element. Locator: '{locator}'", ex);
            }
        }

        public string GetText(By locator)
        {
            try
            {
                return wait.Until(d => d.FindElement(locator)).Text;
            }
            catch (Exception ex)
            {
                throw new WebDriverActionException($"Failed to get text from element. Locator: '{locator}'", ex);
            }
        }
    }
}
