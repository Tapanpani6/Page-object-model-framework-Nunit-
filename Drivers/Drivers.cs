using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace POMFramework.Drivers
{
     public class Driver
    {
        public IWebDriver CreateDriver()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            return driver;
        }
    }
}

   


