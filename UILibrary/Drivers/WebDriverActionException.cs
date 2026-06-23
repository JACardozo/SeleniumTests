using System;

namespace UILibrary.Drivers
{
    public class WebDriverActionException : Exception
    {
        public WebDriverActionException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}