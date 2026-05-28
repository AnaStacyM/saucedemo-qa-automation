using Microsoft.Playwright;
using System.Threading.Tasks;
using saucedemo_tests.Tests.TestData;

namespace saucedemo_tests.Pages
{
    /// <summary>
    /// Page Object for the SauceDemo Checkout Complete (order confirmation) page.
    /// </summary>
    public class CheckoutCompletePage
    {
        private readonly IPage _page;

        public CheckoutCompletePage(IPage page) => _page = page;

        /// <summary>
        /// Returns true when the "Thank you for your order!" confirmation header is visible.
        /// </summary>
        public async Task<bool> IsOrderSuccessfulAsync() =>
            await _page.IsVisibleAsync($"text={TestConstants.Messages.OrderConfirmation}");
    }
}
