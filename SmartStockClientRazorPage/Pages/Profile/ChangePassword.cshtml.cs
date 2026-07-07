using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SmartStockClientRazorPage.Pages.Profile
{
    [Authorize]
    public class ChangePasswordModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}

