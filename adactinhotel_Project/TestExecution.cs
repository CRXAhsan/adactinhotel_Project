using Maju_Automation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace adactinhotel_Project
{
    [TestClass]
    public class TestExecution
    {
        LoginPage loginPage = new LoginPage();

        [TestMethod]
        public void LoginWithValidData()
        {
            // start browser
            CorePage.SeleniumInIt();

            // login
            loginPage.Login("https://adactinhotelapp.com/", "mohsinmehboob13", "81US0P");

            var wait = new WebDriverWait(CorePage.driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(By.ClassName("welcome_menu")));

            // Navigate (or rely on redirect) to SearchHotel
            CorePage.driver.Navigate().GoToUrl("https://adactinhotelapp.com/SearchHotel.php");

            // fill search form and submit
            var searchPage = new SearchHotelPage();
            searchPage.Search(
                location: "Sydney",
                hotel: "Hotel Creek",
                roomType: "Standard",
                roomNos: "1 - One",
                checkInDate: "06/12/2025",
                checkOutDate: "07/12/2025",
                adults: "2 - Two",
                children: "0 - None");

            // wait for results (radio button) and select first result then continue
            var selectPage = new SelectHotelPage();
            selectPage.SelectFirstAndContinue();

            // now on BookHotel.php - fill booking details and click Book Now
            var bookPage = new BookHotelPage();
            // Use dummy 16-digit credit card and valid select values
            bookPage.Book(
                fName: "John",
                lName: "Doe",
                billingAddress: "123 Test Street, Sydney",
                creditCardNumber: "4111111111111111",
                creditCardTypeValue: "VISA",
                expMonthValue: "12",
                expYearValue: "2025",
                cvv: "123");

            // wait until booking confirmation page loads
            wait.Until(d => d.Url.Contains("BookingConfirm.php"));

            // assertion: booking confirmation page opened -> test passes
            Assert.IsTrue(CorePage.driver.Url.Contains("BookingConfirm.php"));

            // Do not close the browser as requested. Pause briefly for inspection.
            Thread.Sleep(2000);
        }

        [TestMethod]
        public void LoginWithInValidData()
        {
            // start browser
            CorePage.SeleniumInIt();

            loginPage.Login("https://adactinhotelapp.com/", "mohsinmehboob12", "81US00");

            // wait for auth error
            var wait = new WebDriverWait(CorePage.driver, TimeSpan.FromSeconds(10));
            var error = wait.Until(d => d.FindElement(By.ClassName("auth_error")));

            // assertion
            string actualText = error.Text;
            Assert.AreEqual("Invalid Login details or Your Password might have expired. Click here to reset your password", actualText);

            Thread.Sleep(1000);
            CorePage.driver.Quit();
        }
    }
}