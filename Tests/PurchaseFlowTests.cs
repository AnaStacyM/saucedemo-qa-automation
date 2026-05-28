using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.IO;
using System.Threading.Tasks;
using saucedemo_tests.Pages;
using saucedemo_tests.Tests.TestData;

namespace saucedemo_tests.Tests
{
    /// <summary>
    /// End-to-end tests covering the T-shirt purchase flow on SauceDemo.
    ///
    /// Test case TC-01: Complete T-shirt purchase flow (happy path)
    /// ─────────────────────────────────────────────────────────────
    /// Preconditions:
    ///   - SAUCE_USERNAME / SAUCE_PASSWORD environment variables are set,
    ///     or the public demo credentials are used as fallback.
    ///   - Network access to https://www.saucedemo.com is available.
    ///
    /// Steps:
    ///    1  Navigate to the SauceDemo login page
    ///    2  Log in with valid credentials
    ///    3  Verify the Products page is displayed
    ///    4  Add "Sauce Labs Bolt T-Shirt" to the cart
    ///    5  Verify the Remove button appears (item in cart)
    ///    6  Verify the cart badge shows 1 item
    ///    7  Navigate to the shopping cart
    ///    8  Verify the cart page is displayed
    ///    9  Verify the correct product name and price are shown in the cart
    ///   10  Proceed to checkout
    ///   11  Fill in first name, last name, and postal code; continue to overview
    ///   12  Verify the item appears on the order overview page
    ///   13  Click Finish
    ///   14  Verify the order confirmation message is displayed
    ///
    /// Expected result:
    ///   "Thank you for your order!" confirmation is shown on the final page.
    ///
    /// ─────────────────────────────────────────────────────────────
    ///
    /// Test case TC-02: Locked-out user cannot log in
    /// ─────────────────────────────────────────────────────────────
    /// Steps:
    ///    1  Navigate to the SauceDemo login page
    ///    2  Attempt to log in as "locked_out_user"
    ///    3  Verify an error message is displayed
    ///    4  Verify the user remains on the login page
    ///
    /// Expected result:
    ///   "Epic sadface: Sorry, this user has been locked out." error is shown.
    /// </summary>
    [TestFixture]
    public class PurchaseFlowTests
    {
        private IPlaywright _playwright;
        private IBrowser    _browser;
        private IPage       _page;

        private static readonly string Username =
            Environment.GetEnvironmentVariable("SAUCE_USERNAME") ?? "standard_user";

        private static readonly string Password =
            Environment.GetEnvironmentVariable("SAUCE_PASSWORD") ?? "secret_sauce";

        // ──────────────────────────────────────────────────────────
        // Setup / Teardown
        // ──────────────────────────────────────────────────────────

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });

            _page = await _browser.NewPageAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            // Capture a screenshot on failure so failures are easy to investigate
            if (TestContext.CurrentContext.Result.Outcome.Status ==
                NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                var screenshotsDir = Path.Combine(
                    TestContext.CurrentContext.WorkDirectory, "Screenshots");

                Directory.CreateDirectory(screenshotsDir);

                var fileName = Path.Combine(
                    screenshotsDir,
                    $"{TestContext.CurrentContext.Test.Name}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.png");

                await _page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path     = fileName,
                    FullPage = true
                });

                TestContext.AddTestAttachment(fileName, "Failure screenshot");
                TestContext.WriteLine($"Screenshot saved: {fileName}");
            }

            if (_page    != null) await _page.CloseAsync();
            if (_browser != null) await _browser.CloseAsync();
            _playwright?.Dispose();
        }

        // ──────────────────────────────────────────────────────────
        // TC-01 — Happy path
        // ──────────────────────────────────────────────────────────

        [Test]
        [Description("TC-01: Verifies a standard user can add the Bolt T-Shirt to the cart and complete a full purchase.")]
        public async Task CompletePurchase_ShouldFinishSuccessfully()
        {
            // Step 1–2: Navigate to login page and sign in
            var loginPage = new LoginPage(_page);
            await loginPage.GoToAsync();
            await loginPage.LoginAsync(Username, Password);

            // Step 3: Products page is displayed
            var productsPage = new ProductsPage(_page);
            Assert.IsTrue(
                await productsPage.IsPageTitleVisibleAsync(),
                "Products page title was not visible after login.");

            // Step 4: Add T-Shirt to cart
            await productsPage.AddTShirtToCartAsync();

            // Step 5: Remove button confirms item was added
            Assert.IsTrue(
                await productsPage.IsRemoveButtonVisibleAsync(),
                "Remove button not visible — T-Shirt may not have been added to cart.");

            // Step 6: Cart badge reflects one item
            Assert.AreEqual(
                "1",
                await productsPage.GetCartBadgeCountAsync(),
                "Cart badge should show 1 item after adding the T-Shirt.");

            // Step 7: Open cart
            await productsPage.GoToCartAsync();

            // Step 8: Cart page is displayed
            var cartPage = new CartPage(_page);
            Assert.IsTrue(
                await cartPage.IsPageTitleVisibleAsync(),
                "Cart page title not visible after navigating to cart.");

            // Step 9: Correct item name and price
            Assert.IsTrue(
                await cartPage.IsItemInCartAsync(TestConstants.Products.TShirtName),
                $"Expected item '{TestConstants.Products.TShirtName}' was not found in the cart.");

            Assert.AreEqual(
                TestConstants.Products.TShirtPrice,
                await cartPage.GetItemPriceAsync(),
                "T-Shirt price in cart does not match the expected value.");

            // Step 10: Proceed to checkout
            await cartPage.CheckoutAsync();

            // Step 11: Fill in customer info
            var checkoutPage = new CheckoutPage(_page);
            Assert.IsTrue(
                await checkoutPage.IsPageTitleVisibleAsync(),
                "Checkout information page was not displayed.");

            await checkoutPage.FillCheckoutInfoAsync(
                firstName: TestConstants.Customer.FirstName,
                lastName:  TestConstants.Customer.LastName,
                zip:       TestConstants.Customer.PostalCode);

            // Step 12: Item is visible on order overview
            Assert.IsTrue(
                await checkoutPage.IsOverviewItemVisibleAsync(TestConstants.Products.TShirtName),
                "T-Shirt was not shown on the checkout overview page.");

            // Step 13: Finish
            await checkoutPage.FinishAsync();

            // Step 14: Confirmation is shown
            var completePage = new CheckoutCompletePage(_page);
            Assert.IsTrue(
                await completePage.IsOrderSuccessfulAsync(),
                $"Order confirmation was not displayed. Expected: '{TestConstants.Messages.OrderConfirmation}'");
        }

        // ──────────────────────────────────────────────────────────
        // TC-02 — Negative path: locked-out user
        // ──────────────────────────────────────────────────────────

        [Test]
        [Description("TC-02: Verifies a locked-out user receives an error message and cannot access the products page.")]
        public async Task LockedOutUser_ShouldSeeErrorMessage()
        {
            var loginPage = new LoginPage(_page);
            await loginPage.GoToAsync();
            await loginPage.LoginAsync("locked_out_user", "secret_sauce");

            // Error message is displayed
            var errorMessage = await loginPage.GetErrorMessageAsync();
            Assert.AreEqual(
                TestConstants.Messages.LockedOutError,
                errorMessage,
                "Expected locked-out error message was not shown.");

            // User remains on the login page (URL has not changed)
            Assert.That(
                _page.Url,
                Does.Contain("saucedemo.com"),
                "User should remain on the SauceDemo login page.");

            Assert.IsFalse(
                _page.Url.Contains("inventory"),
                "Locked-out user should not reach the inventory/products page.");
        }
    }
}
