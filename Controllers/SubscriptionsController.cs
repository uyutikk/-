using ElectronicLibraryAdmin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ElectronicLibraryAdmin.Controllers
{
    [Authorize]
    public class SubscriptionsController : Controller
    {
        private readonly ElectronicLibraryContext _context;

        public SubscriptionsController(ElectronicLibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var subscriptions = await _context.Subscriptions.Include(s => s.User).ToListAsync();
            return View(subscriptions);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var subscription = await _context.Subscriptions.Include(s => s.User).FirstOrDefaultAsync(m => m.IdSubscription == id);
            if (subscription == null) return NotFound();
            return View(subscription);
        }

        public IActionResult Create()
        {
            ViewBag.Users = _context.Users.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSubscription,UserId,Name,Price,StartDate,EndDate")] Subscription subscription)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subscription);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Users = _context.Users.ToList();
            return View(subscription);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var subscription = await _context.Subscriptions.FindAsync(id);
            if (subscription == null) return NotFound();
            ViewBag.Users = _context.Users.ToList();
            return View(subscription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSubscription,UserId,Name,Price,StartDate,EndDate")] Subscription subscription)
        {
            if (id != subscription.IdSubscription) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subscription);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Subscriptions.Any(e => e.IdSubscription == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Users = _context.Users.ToList();
            return View(subscription);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var subscription = await _context.Subscriptions.Include(s => s.User).FirstOrDefaultAsync(m => m.IdSubscription == id);
            if (subscription == null) return NotFound();
            return View(subscription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subscription = await _context.Subscriptions.FindAsync(id);
            if (subscription != null)
            {
                _context.Subscriptions.Remove(subscription);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}