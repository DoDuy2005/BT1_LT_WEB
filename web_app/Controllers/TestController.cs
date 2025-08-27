using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using web_app.Models;

namespace web_app.Controllers
{
        public class TestController : Controller
        {
            public IActionResult Index()
            {
                ViewBag.Message = "Chào mừng bạn đến với UTC!";
                return View();
            }

            public IActionResult About()
            {
                ViewBag.Message = "Đây là trang của trường UTC";
                return View();
            }
        }
}