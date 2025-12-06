using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace adactinhotel_Project
{
    public class SelectHotelPage : CorePage
    {
        #region Locators
        public static By radio0 = By.Id("radiobutton_0");
        public static By continueBtn = By.Id("continue");
        #endregion

        #region Methods
        public void SelectFirstAndContinue()
        {
            if (driver == null)
                SeleniumInIt();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(radio0));

            // select radio and click continue
            driver.FindElement(radio0).Click();
            driver.FindElement(continueBtn).Click();
        }
        #endregion
    }
}