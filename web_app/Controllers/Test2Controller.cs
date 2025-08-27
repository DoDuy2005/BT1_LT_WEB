using Microsoft.AspNetCore.Mvc;

namespace Day02LabMVC.Controllers
{
    public class Test2Controller : Controller
    {
        public IActionResult List()
        {
            var products = new List<string> { "Laptop", "Điện thoại" };
            return View(products);
        }

        public IActionResult Detail(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }
    }
}
