using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace adactinhotel_Project
{
    public class CorePage
    {
        public static IWebDriver driver;

        public static IWebDriver SeleniumInIt()
        {
            if (driver != null)
                return driver;

            var options = new ChromeOptions();
            // Uncomment the next line to run headless for CI
            // options.AddArgument("--headless");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");

            driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            return driver;
        }
    }
}