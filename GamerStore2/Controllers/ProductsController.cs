using Microsoft.AspNetCore.Mvc;
using GamerStore2.Models;

namespace GamerStore2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly GamerDbContext _context;

        // .NET автоматично ни подава връзката към MySQL тук
        public ProductsController(GamerDbContext context)
        {
            _context = context;
        }

        // Този метод отваря страницата с каталога ни
        public IActionResult Index()
        {
            var allProducts = _context.Products.ToList();
            return View(allProducts);
        }

        // МЕТОД ЗА СТРАНИЦАТА „ПРЕГЛЕД“ (DETAILS)
        public IActionResult Details(int id)
        {
            // Намираме продукта в MySQL по неговото уникално ID
            var product = _context.Products.Find(id);

            // Ако продуктът не съществува в базата данни, връщаме грешка
            if (product == null)
            {
                return NotFound();
            }

            // Изпращаме продукта към страницата за визуализация
            return View(product);
        }
    }
}
