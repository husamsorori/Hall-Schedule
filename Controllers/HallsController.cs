using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using hall_schuiling.Models;
using Microsoft.AspNetCore.Authorization;

namespace Hall_Schedule.Controllers
{
    [Authorize]
    public class HallsController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public HallsController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Halls
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.Halls.Include(h => h.Building);
            return View(await applicstionDbContext.ToListAsync());
        }

        // GET: Halls/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var hall = await _context.Halls
                .Include(h => h.Building)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hall == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(hall);
        }

        // GET: Halls/Create
        public IActionResult Create()
        {
            ViewData["BuildingId"] = new SelectList(_context.Buildings, "Id", "Name");
            ViewBag.TypeOptions = new List<SelectListItem>
{
    new SelectListItem { Value = "قاعة", Text = "قاعة" },
    new SelectListItem { Value = "معمل", Text = "معمل" }
};
            return View();
        }

        // POST: Halls/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,capacity,Type,Address,BuildingId")] Hall hall)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hall);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            ViewData["BuildingId"] = new SelectList(_context.Buildings, "Id", "Name", hall.BuildingId);
            return View(hall);
        }
         public IActionResult New()
        {
            ViewData["BuildingId"] = new SelectList(_context.Buildings, "Id", "Name");
			ViewBag.Buildings = new List<string> { "A", "B" };
			ViewBag.Capacities = new List<int> { 50, 100 };
			return View();
        }

        // POST: Halls/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> New([Bind("Id,Name,capacity,Address,BuildingId")] Hall hall)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hall);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BuildingId"] = new SelectList(_context.Buildings, "Id", "Name", hall.BuildingId);
            return View(hall);
        }

        // GET: Halls/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var hall = await _context.Halls.FindAsync(id);
            if (hall == null)
            {
				return RedirectToAction(nameof(Index));
			}
            ViewData["BuildingId"] = new SelectList(_context.Buildings, "Id", "Name", hall.BuildingId);
            return View(hall);
        }

        // POST: Halls/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Type,capacity,Address,BuildingId")] Hall hall)
        {
            if (id != hall.Id)
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hall);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HallExists(hall.Id))
                    {
                        return Json(new { success = true });
                    }
                    else
                    {
                        throw;
                    }
                }
                return Json(new { success = true });
            }
            ViewData["BuildingId"] = new SelectList(_context.Buildings, "Id", "Id", hall.BuildingId);
            return View(hall);
        }

        // GET: Halls/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var hall = await _context.Halls
                .Include(h => h.Building)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hall == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(hall);
        }

        // POST: Halls/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hall = await _context.Halls.FindAsync(id);
            if (hall != null)
            {
                _context.Halls.Remove(hall);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HallExists(int id)
        {
            return _context.Halls.Any(e => e.Id == id);
        }
    }
}
