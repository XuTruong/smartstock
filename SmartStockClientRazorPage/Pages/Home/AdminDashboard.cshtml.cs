using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SmartStockClientRazorPage.Pages.Home
{
    [Authorize(Roles = "Admin,Manager")]
    public class AdminDashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
