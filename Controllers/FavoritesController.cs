using ElectronicLibraryAdmin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ElectronicLibraryAdmin.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly ElectronicLibraryContext _context;

        public FavoritesController(ElectronicLibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var favorites = await _context.Favorites
                .Include(f => f.User)
                .Include(f => f.Book)
                .ToListAsync();
            return View(favorites);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var favorite = await _context.Favorites
                .Include(f => f.User)
                .Include(f => f.Book)
                .FirstOrDefaultAsync(m => m.IdFavorites == id);
            if (favorite == null) return NotFound();
            return View(favorite);
        }

        public IActionResult Create()
        {
            ViewBag.Users = _context.Users.ToList();
            ViewBag.Books = _context.Books.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdFavorites,UserId,BookId,DateAdded")] Favorite favorite)
        {
            if (ModelState.IsValid)
            {
                _context.Add(favorite);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Users = _context.Users.ToList();
            ViewBag.Books = _context.Books.ToList();
            return View(favorite);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var favorite = await _context.Favorites.FindAsync(id);
            if (favorite == null) return NotFound();
            ViewBag.Users = _context.Users.ToList();
            ViewBag.Books = _context.Books.ToList();
            return View(favorite);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdFavorites,UserId,BookId,DateAdded")] Favorite favorite)
        {
            if (id != favorite.IdFavorites) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(favorite);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Favorites.Any(e => e.IdFavorites == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Users = _context.Users.ToList();
            ViewBag.Books = _context.Books.ToList();
            return View(favorite);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var favorite = await _context.Favorites
                .Include(f => f.User)
                .Include(f => f.Book)
                .FirstOrDefaultAsync(m => m.IdFavorites == id);
            if (favorite == null) return NotFound();
            return View(favorite);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var favorite = await _context.Favorites.FindAsync(id);
            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}