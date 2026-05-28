namespace saucedemo_tests.Tests.TestData
{
    /// <summary>
    /// Central place for all test data constants used across the test suite.
    /// Keeping these in one file makes maintenance easier when the application changes.
    /// </summary>
    public static class TestConstants
    {
        public static class Urls
        {
            public const string BaseUrl = "https://www.saucedemo.com/";
        }

        public static class Products
        {
            public const string TShirtName  = "Sauce Labs Bolt T-Shirt";
            public const string TShirtPrice = "$15.99";
            public const string TShirtAddButtonId    = "add-to-cart-sauce-labs-bolt-t-shirt";
            public const string TShirtRemoveButtonId = "remove-sauce-labs-bolt-t-shirt";
        }

        public static class Customer
        {
            public const string FirstName  = "Anastasija";
            public const string LastName   = "Metelica";
            public const string PostalCode = "LV-1082";
        }

        public static class Messages
        {
            public const string OrderConfirmation   = "Thank you for your order!";
            public const string LockedOutError      = "Epic sadface: Sorry, this user has been locked out.";
        }
    }
}
