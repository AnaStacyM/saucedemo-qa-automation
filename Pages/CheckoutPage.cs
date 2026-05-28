using Microsoft.Playwright;
using System.Threading.Tasks;

namespace saucedemo_tests.Pages
{
    /// <summary>
    /// Page Object for the SauceDemo Checkout pages.
    /// Covers the information entry step (step one) and the order overview step (step two).
    /// </summary>
    public class CheckoutPage
    {
        private readonly IPage _page;

        public CheckoutPage(IPage page) => _page = page;

        /// <summary>Check whether the checkout information form page title is visible.</summary>
        public async Task<bool> IsPageTitleVisibleAsync() =>
            await _page.IsVisibleAsync(".title");

        /// <summary>
        /// Fill in customer information on the checkout step-one form and continue
        /// to the order overview page.
        /// </summary>
        public async Task FillCheckoutInfoAsync(string firstName, string lastName, string zip)
        {
            await _page.FillAsync("#first-name", firstName);
            await _page.FillAsync("#last-name", lastName);
            await _page.FillAsync("#postal-code", zip);
            await _page.ClickAsync("#continue");
        }

        /// <summary>
        /// Check whether the specified item name is visible on the order overview page.
        /// </summary>
        public async Task<bool> IsOverviewItemVisibleAsync(string itemName) =>
            await _page.IsVisibleAsync($"text={itemName}");

        /// <summary>Click the Finish button to complete the purchase.</summary>
        public async Task FinishAsync() =>
            await _page.ClickAsync("#finish");
    }
}
