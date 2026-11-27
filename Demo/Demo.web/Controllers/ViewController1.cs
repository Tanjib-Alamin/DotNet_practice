using Demo.web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo.web.Controllers
{
    public class ViewController1 : Controller
    {
    
        public IActionResult Index()
        {
            ViewModelTst model = new ViewModelTst();
            model.Username = "Alamin";
           
            return View("~/Views/ViewController1/Index.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(string Username, string Password)
        {
           // return View("~/Views/ViewController1/Index.cshtml", model);
            return View("~/Views/ViewController1/Index.cshtml");
        }
    }
}
