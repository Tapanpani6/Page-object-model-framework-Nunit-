using NUnit.Framework;
using System;
using POMFramework.Drivers;
using OpenQA.Selenium;
using POMFramework.Pages;

namespace POMFramework.Tests;
public class Test
{
    IWebDriver driver;
    [SetUp]
    public void Setup()
{
    Driver drivers = new Driver();
    driver = drivers.CreateDriver();
}
    [Test]
    public void FacebookLoginTest()
    {
        driver.Navigate().GoToUrl("https://www.facebook.com");
        PagesFacebookLoginPage loginPage = new PagesFacebookLoginPage(driver);
        loginPage.Login("test@gmail.com", "Password");
        Assert.IsTrue(driver.Url.Contains("facebook.com"));
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(20);

    }
    [TearDown]
    public void Teardown()
    {
        if (driver != null)
    {
        driver.Quit();
        driver.Dispose();
    }
    }

}