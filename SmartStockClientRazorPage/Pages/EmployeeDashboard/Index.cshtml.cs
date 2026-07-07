using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SmartStockClientRazorPage.Pages.EmployeeDashboard
{
    [Authorize(Roles = "Staff")]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
