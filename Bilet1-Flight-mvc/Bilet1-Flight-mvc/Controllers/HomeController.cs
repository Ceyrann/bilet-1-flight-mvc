using Bilet1_Flight_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Bilet1_Flight_mvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

     
    }
}
