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
    
    public class CollegesController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public CollegesController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Colleges
        public async Task<IActionResult> Index()
        {
            var model = await _context.Colleges.Include(x => x.Building).ToListAsync();

			return View(model);
        }

        // GET: Colleges/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var college = await _context.Colleges
                .FirstOrDefaultAsync(m => m.Id == id);
            if (college == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(college);
        }

        // GET: Colleges/Create
        public async Task<IActionResult> Create()
        {
            var buildings = await _context.Buildings.ToListAsync();
            ViewData["Buildings"] = new SelectList(buildings, "Id", "Name");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,BuildingId")] College college)
        {
            if (ModelState.IsValid)
            {
                _context.Add(college);
                await _context.SaveChangesAsync();
                return Json(new { success = true }); // إرسال نجاح العملية

            }

            // إذا كان هناك خطأ في التحقق من الصحة، أعد إرسال النموذج إلى الـ Partial View
            var buildings = await _context.Buildings.ToListAsync();
            ViewData["Buildings"] = new SelectList(buildings, "Id", "Name");
            return PartialView("Create", college);
        }

        //public async Task<IActionResult> Create()
        //{
        //    var building = await _context.Buildings.ToListAsync();
        //    ViewData["Buildings"]=new SelectList(building,"Id","Name");
        //    return PartialView();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Name,BuildingId")] College college)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(college);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return PartialView(college);
        //}

        // GET: Colleges/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var college = await _context.Colleges.FindAsync(id);
            if (college == null)
            {
				return RedirectToAction(nameof(Index));
			}
            var building = await _context.Buildings.ToListAsync();
            ViewData["Buildings"] = new SelectList(building, "Id", "Name");
            return View(college);
        }

        // POST: Colleges/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,BuildingId")] College college)
        {
            if (id != college.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(college);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CollegeExists(college.Id))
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
            return View(college);
        }

        // GET: Colleges/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var college = await _context.Colleges
                .FirstOrDefaultAsync(m => m.Id == id);
            if (college == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(college);
        }

        // POST: Colleges/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var college = await _context.Colleges.FindAsync(id);
            if (college != null)
            {
                _context.Colleges.Remove(college);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CollegeExists(int id)
        {
            return _context.Colleges.Any(e => e.Id == id);
        }
    }
}
