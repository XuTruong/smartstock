using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SmartStockClientRazorPage.Pages.Home
{
    [Authorize(Roles = "Staff")]
    public class EmployeeDashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
