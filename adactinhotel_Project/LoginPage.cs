using System;
using adactinhotel_Project;
using OpenQA.Selenium;

namespace Maju_Automation
{
    public class LoginPage : CorePage
    {
        #region Locators
        public static By usernameTXT = By.Id("username");
        #endregion

        #region Method
        public void Login(string url, string username, string password)
        {
            // Ensure driver is initialized
            if (driver == null)
                SeleniumInIt();

            // Maximize the driver window
            driver.Manage().Window.Maximize();

            // go to url (trim to remove accidental spaces)
            driver.Navigate().GoToUrl(url.Trim());

            // fill the user name
            driver.FindElement(usernameTXT).SendKeys(username);

            // fill the password
            driver.FindElement(By.Id("password")).SendKeys(password);

            // click on login button
            driver.FindElement(By.Id("login")).Click();
        }
        #endregion
    }
}