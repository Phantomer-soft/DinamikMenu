using Microsoft.AspNetCore.Mvc;
using DinamikMenu.Models;
using DinamikMenu.Data;
using Microsoft.EntityFrameworkCore;

namespace DinamikMenu.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuContext _context;

        public MenuController(MenuContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View (await _context.Yemekler.ToListAsync());
        }
    }
}
