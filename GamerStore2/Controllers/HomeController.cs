using Microsoft.AspNetCore.Mvc;
using GamerStore2.Models;

namespace GamerStore2.Controllers
{
    public class HomeController : Controller
    {
        // начална страница
        public IActionResult Index()
        {
            return View();
        }

        // Метод за страницата Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        // метод за страница контакти
        public IActionResult Kontakti()
        {
            return View();
        }

    }
}

