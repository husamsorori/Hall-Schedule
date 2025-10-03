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
    public class GroupsController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public GroupsController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Groups
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.Groups.Include(x => x.Specialization).ToListAsync();
            return View(await applicstionDbContext);
        }

        // GET: Groups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var @group = await _context.Groups
                .Include(x => x.Level)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (@group == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(@group);
        }

        // GET: Groups/Create
        public IActionResult Create()
        {
            //ViewData["LevelId"] = new SelectList(_context.Levels, "Id", "Name");
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Name");

            ViewBag.DaysOfWeek = new List<SelectListItem>
{
    new SelectListItem { Value = "الاول", Text = "الاول" },
    new SelectListItem { Value = "الثاني", Text = "الثاني" },
    new SelectListItem { Value = "الثالث", Text = "الثالث" },
    new SelectListItem { Value = "الرابع", Text = "الرابع" },
    new SelectListItem { Value = "الخامس", Text = "الخامس" },
    new SelectListItem { Value = "السادس", Text = "السادس" },
    new SelectListItem { Value = "السابع", Text = "السابع" }
};
            return View();
        }

        // POST: Groups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Level,Number_s,SpecializationId")] Group @group)
        {
            if (ModelState.IsValid)
            {
                _context.Add(@group);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            //ViewData["LevelId"] = new SelectList(_context.Levels, "Id", "Name", @group.LevelId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Name", @group.SpecializationId);

            return View(@group);
        }

        // GET: Groups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var @group = await _context.Groups.FindAsync(id);
            if (@group == null)
            {
				return RedirectToAction(nameof(Index));
			}
            //ViewData["LevelId"] = new SelectList(_context.Levels, "Id", "Name", @group.LevelId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Name", @group.SpecializationId);

            return View(@group);
        }

        // POST: Groups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Number,Level,Number_s,SpecializationId")] Group @group)
        {
            if (id != @group.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@group);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GroupExists(@group.Id))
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
            //ViewData["LevelId"] = new SelectList(_context.Levels, "Id", "Name", @group.LevelId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Name", @group.SpecializationId);
            return View(@group);

        }

        // GET: Groups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var @group = await _context.Groups
                
                .FirstOrDefaultAsync(m => m.Id == id);
            if (@group == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(@group);
        }

        // POST: Groups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @group = await _context.Groups.FindAsync(id);
            if (@group != null)
            {
                _context.Groups.Remove(@group);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GroupExists(int id)
        {
            return _context.Groups.Any(e => e.Id == id);
        }
    }
}
