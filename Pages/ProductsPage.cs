using Microsoft.Playwright;
using System.Threading.Tasks;
using saucedemo_tests.Tests.TestData;

namespace saucedemo_tests.Pages
{
    /// <summary>
    /// Page Object for the SauceDemo Products (inventory) page.
    /// Handles product selection, cart badge verification, and cart navigation.
    /// </summary>
    public class ProductsPage
    {
        private readonly IPage _page;

        public ProductsPage(IPage page) => _page = page;

        /// <summary>Check whether the "Products" page title is visible.</summary>
        public async Task<bool> IsPageTitleVisibleAsync() =>
            await _page.IsVisibleAsync(".title");

        /// <summary>Add the "Sauce Labs Bolt T-Shirt" to the shopping cart.</summary>
        public async Task AddTShirtToCartAsync() =>
            await _page.ClickAsync($"#{TestConstants.Products.TShirtAddButtonId}");

        /// <summary>
        /// Check whether the Remove button is visible for the T-Shirt,
        /// confirming the item was successfully added to the cart.
        /// </summary>
        public async Task<bool> IsRemoveButtonVisibleAsync() =>
            await _page.IsVisibleAsync($"#{TestConstants.Products.TShirtRemoveButtonId}");

        /// <summary>Return the cart item count shown in the top-navigation badge.</summary>
        public async Task<string> GetCartBadgeCountAsync() =>
            await _page.InnerTextAsync(".shopping_cart_badge");

        /// <summary>Click the cart icon to navigate to the shopping cart page.</summary>
        public async Task GoToCartAsync() =>
            await _page.ClickAsync(".shopping_cart_link");
    }
}
