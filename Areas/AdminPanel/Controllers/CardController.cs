using Microsoft.AspNetCore.Mvc;
using MVC_SHOP.Data;
using MVC_SHOP.Models;

namespace MVC_SHOP.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class CardController : Controller
    {
        private ShopDbContext _context { get; }
        public CardController(ShopDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Card);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Card model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _context.Card.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int? id)
        {
            var existItem = _context.Card.FirstOrDefault(item => item.Id == id);
            if (existItem == null)
            {
                return NotFound();
            }
            _context.Card.Remove(existItem);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int? id)
        {
            var existItem = _context.Card.FirstOrDefault(item => item.Id == id);
            if (existItem == null)
            {
                return NotFound();
            }
            return View(existItem);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, Card model)
        {
            var existItem = _context.Card.FirstOrDefault(item => item.Id == id);
            if(existItem == null)
            {
                return NotFound();
            }
            existItem.ImageURL = model.ImageURL;
            existItem.Title = model.Title;
            existItem.NewPrice = model.NewPrice;
            existItem.OldPrice = model.OldPrice;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
    }
}
