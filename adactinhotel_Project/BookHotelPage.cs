using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace adactinhotel_Project
{
    public class BookHotelPage : CorePage
    {
        #region Locators
        public static By firstName = By.Id("first_name");
        public static By lastName = By.Id("last_name");
        public static By address = By.Id("address");
        public static By ccNum = By.Id("cc_num");
        public static By ccType = By.Id("cc_type");
        public static By ccExpMonth = By.Id("cc_exp_month");
        public static By ccExpYear = By.Id("cc_exp_year");
        public static By ccCvv = By.Id("cc_cvv");
        public static By bookNow = By.Id("book_now");
        #endregion

        #region Methods
        public void Book(
            string fName,
            string lName,
            string billingAddress,
            string creditCardNumber,
            string creditCardTypeValue, // e.g. "VISA", "MAST", "AMEX", "OTHR"
            string expMonthValue,       // numeric string e.g. "12"
            string expYearValue,        // numeric string e.g. "2025"
            string cvv)
        {
            if (driver == null)
                SeleniumInIt();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(firstName));

            driver.FindElement(firstName).Clear();
            driver.FindElement(firstName).SendKeys(fName);

            driver.FindElement(lastName).Clear();
            driver.FindElement(lastName).SendKeys(lName);

            driver.FindElement(address).Clear();
            driver.FindElement(address).SendKeys(billingAddress);

            driver.FindElement(ccNum).Clear();
            driver.FindElement(ccNum).SendKeys(creditCardNumber);

            new SelectElement(driver.FindElement(ccType)).SelectByValue(creditCardTypeValue);
            new SelectElement(driver.FindElement(ccExpMonth)).SelectByValue(expMonthValue);
            new SelectElement(driver.FindElement(ccExpYear)).SelectByValue(expYearValue);

            driver.FindElement(ccCvv).Clear();
            driver.FindElement(ccCvv).SendKeys(cvv);

            driver.FindElement(bookNow).Click();
        }
        #endregion
    }
}
