using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace SmartStockClientMVC.Controllers
{
    [Authorize]
    [Route("[controller]")]
    public class InventoryController : Controller
    {
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            return View();
        }

        [Route("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [Route("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            ViewBag.Id = id;
            return View();
        }

        [Route("Details/{id}")]
        public IActionResult Details(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
