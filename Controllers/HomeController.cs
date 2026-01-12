using Microsoft.AspNetCore.Mvc;
using MVC_SHOP.Data;

namespace MVC_SHOP.Controllers
{
    public class HomeController : Controller
    {
        private ShopDbContext _context { get; }
        public HomeController(ShopDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Card);
        }
    }
}
