using Microsoft.Playwright;
using System.Threading.Tasks;

namespace saucedemo_tests.Pages
{
    /// <summary>
    /// Page Object for the SauceDemo login page (https://www.saucedemo.com/).
    /// Handles navigation and authentication.
    /// </summary>
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page) => _page = page;

        /// <summary>Navigate to the SauceDemo login page.</summary>
        public async Task GoToAsync() =>
            await _page.GotoAsync("https://www.saucedemo.com/");

        /// <summary>Fill in credentials and submit the login form.</summary>
        public async Task LoginAsync(string username, string password)
        {
            await _page.FillAsync("#user-name", username);
            await _page.FillAsync("#password", password);
            await _page.ClickAsync("#login-button");
        }

        /// <summary>Return the error message text shown after a failed login attempt.</summary>
        public async Task<string> GetErrorMessageAsync() =>
            await _page.InnerTextAsync("[data-test='error']");
    }
}
