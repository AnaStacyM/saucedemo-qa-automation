using Microsoft.Playwright;
using System.Threading.Tasks;

namespace saucedemo_tests.Pages
{
    /// <summary>
    /// Page Object for the SauceDemo Shopping Cart page.
    /// Handles cart item verification and checkout navigation.
    /// </summary>
    public class CartPage
    {
        private readonly IPage _page;

        public CartPage(IPage page) => _page = page;

        /// <summary>Check whether the "Your Cart" page title is visible.</summary>
        public async Task<bool> IsPageTitleVisibleAsync() =>
            await _page.IsVisibleAsync(".title");

        /// <summary>Check whether the specified item name is visible in the cart.</summary>
        public async Task<bool> IsItemInCartAsync(string itemName) =>
            await _page.IsVisibleAsync($"text={itemName}");

        /// <summary>Return the price of the first item in the cart.</summary>
        public async Task<string> GetItemPriceAsync() =>
            await _page.InnerTextAsync(".inventory_item_price");

        /// <summary>Click the Checkout button to proceed to the checkout flow.</summary>
        public async Task CheckoutAsync() =>
            await _page.ClickAsync("#checkout");
    }
}
