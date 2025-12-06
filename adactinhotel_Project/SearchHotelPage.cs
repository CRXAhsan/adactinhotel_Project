using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace adactinhotel_Project
{
    public class SearchHotelPage : CorePage
    {
        #region Locators
        public static By locationDD = By.Id("location");
        public static By hotelsDD = By.Id("hotels");
        public static By roomTypeDD = By.Id("room_type");
        public static By roomNosDD = By.Id("room_nos");
        public static By datepickIn = By.Id("datepick_in");
        public static By datepickOut = By.Id("datepick_out");
        public static By adultRoomDD = By.Id("adult_room");
        public static By childRoomDD = By.Id("child_room");
        public static By submitBtn = By.Id("Submit");
        #endregion

        #region Methods
        public void Search(
            string location,
            string hotel,
            string roomType,
            string roomNos,
            string checkInDate,
            string checkOutDate,
            string adults,
            string children)
        {
            // ensure driver initialized
            if (driver == null)
                SeleniumInIt();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(locationDD));

            // Select dropdown values
            new SelectElement(driver.FindElement(locationDD)).SelectByText(location);
            new SelectElement(driver.FindElement(hotelsDD)).SelectByText(hotel);
            new SelectElement(driver.FindElement(roomTypeDD)).SelectByText(roomType);
            new SelectElement(driver.FindElement(roomNosDD)).SelectByText(roomNos);

            // Set date fields (clear first)
            var inElem = driver.FindElement(datepickIn);
            inElem.Clear();
            inElem.SendKeys(checkInDate);

            var outElem = driver.FindElement(datepickOut);
            outElem.Clear();
            outElem.SendKeys(checkOutDate);

            // Select adults/children
            new SelectElement(driver.FindElement(adultRoomDD)).SelectByText(adults);
            new SelectElement(driver.FindElement(childRoomDD)).SelectByText(children);

            // Click search / submit
            driver.FindElement(submitBtn).Click();
        }
        #endregion
    }
}