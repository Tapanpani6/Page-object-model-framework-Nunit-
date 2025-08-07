using System;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V136.Audits;
using OpenQA.Selenium.Support.Events;

namespace POMFramework.Pages;

public class PagesFacebookLoginPage
{
    private readonly IWebDriver driver;
    public PagesFacebookLoginPage(IWebDriver driver)
    {
        this.driver = driver;
    }
    public IWebElement Emailfield => driver.FindElement(By.XPath("//input[@id='email']"));
    public IWebElement Passwordfield => driver.FindElement(By.Id("pass"));
    public IWebElement Loginbutton => driver.FindElement(By.XPath("//button[@id='u_0_5_7C'][@name='login']"));

    public void Login(string Email, string password)
    {
        Emailfield.SendKeys("Email");
        Passwordfield.SendKeys("Password");
        Loginbutton.Click();
    }
    [TearDown]
        public void Teardown()
        {
            driver.Quit();
        }
}
