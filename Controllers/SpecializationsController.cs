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
    public class SpecializationsController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public SpecializationsController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Specializations
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.Specializations.Include(s => s.Department).ToListAsync();
            return View(await applicstionDbContext);
        }

        // GET: Specializations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var specialization = await _context.Specializations
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (specialization == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(specialization);
        }

        // GET: Specializations/Create

        // POST: Specializations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        public async Task<IActionResult> Create()
        {
            ViewBag.DaysOfWeek = new List<SelectListItem>
        {
            new SelectListItem { Value = "السبت", Text = "السبت" },
            new SelectListItem { Value = "الأحد", Text = "الأحد" },
            new SelectListItem { Value = "الإثنين", Text = "الإثنين" },
            new SelectListItem { Value = "الثلاثاء", Text = "الثلاثاء" },
            new SelectListItem { Value = "الأربعاء", Text = "الأربعاء" },
            new SelectListItem { Value = "الخميس", Text = "الخميس" },
            new SelectListItem { Value = "الجمعة", Text = "الجمعة" }
        };

            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,TeachingDays,DepartmentId")] Specialization specialization)
        {
            if (ModelState.IsValid)
            {
                // لا حاجة إلى استخدام selectedDays، لأن TeachingDays يتم تعيينه في الفورم مباشرة
                _context.Add(specialization);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            // إعادة تحميل القائمة المنسدلة عند وجود خطأ
            ViewBag.DaysOfWeek = new List<SelectListItem>
        {
            new SelectListItem { Value = "السبت", Text = "السبت" },
            new SelectListItem { Value = "الأحد", Text = "الأحد" },
            new SelectListItem { Value = "الإثنين", Text = "الإثنين" },
            new SelectListItem { Value = "الثلاثاء", Text = "الثلاثاء" },
            new SelectListItem { Value = "الأربعاء", Text = "الأربعاء" },
            new SelectListItem { Value = "الخميس", Text = "الخميس" },
            new SelectListItem { Value = "الجمعة", Text = "الجمعة" }
        };

            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", specialization.DepartmentId);
            return View(specialization);
        }
        //    public async Task<IActionResult> Create()
        //    {
        //        ViewBag.DaysOfWeek = new List<SelectListItem>
        //{
        //    new SelectListItem { Value = "السبت", Text = "السبت" },
        //    new SelectListItem { Value = "الأحد", Text = "الأحد" },
        //    new SelectListItem { Value = "الإثنين", Text = "الإثنين" },
        //    new SelectListItem { Value = "الثلاثاء", Text = "الثلاثاء" },
        //    new SelectListItem { Value = "الأربعاء", Text = "الأربعاء" },
        //    new SelectListItem { Value = "الخميس", Text = "الخميس" },
        //    new SelectListItem { Value = "الجمعة", Text = "الجمعة" }
        //};

        //        ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
        //        return View();
        //    }




        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public async Task<IActionResult> Create([Bind("Id,Name,TeachingDays,DepartmentId")] Specialization specialization, string[] selectedDays)
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            specialization.TeachingDays = string.Join(",", selectedDays);
        //            _context.Add(specialization);
        //            await _context.SaveChangesAsync();
        //            return Json(new { success = true });
        //        }

        //        // إعادة تحميل ViewBag.DaysOfWeek عند فشل التحقق
        //        ViewBag.DaysOfWeek = new List<SelectListItem>
        //{
        //    new SelectListItem { Value = "السبت", Text = "السبت" },
        //    new SelectListItem { Value = "الأحد", Text = "الأحد" },
        //    new SelectListItem { Value = "الإثنين", Text = "الإثنين" },
        //    new SelectListItem { Value = "الثلاثاء", Text = "الثلاثاء" },
        //    new SelectListItem { Value = "الأربعاء", Text = "الأربعاء" },
        //    new SelectListItem { Value = "الخميس", Text = "الخميس" },
        //    new SelectListItem { Value = "الجمعة", Text = "الجمعة" }
        //};

        //        ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", specialization.DepartmentId);
        //        return View(specialization);
        //    }

        // GET: Specializations/Edit/5
        //     public async Task<IActionResult> Edit(int? id)
        //     {
        //         if (id == null)
        //         {

        //	return RedirectToAction(nameof(Index));
        //}

        //         var specialization = await _context.Specializations.FindAsync(id);
        //         if (specialization == null)
        //         {
        //	return RedirectToAction(nameof(Index));
        //}

        //         ViewBag.DaysOfWeek = new List<SelectListItem>
        // {
        //     new SelectListItem { Value = "السبت", Text = "السبت" },
        //     new SelectListItem { Value = "الأحد", Text = "الأحد" },
        //     new SelectListItem { Value = "الإثنين", Text = "الإثنين" },
        //     new SelectListItem { Value = "الثلاثاء", Text = "الثلاثاء" },
        //     new SelectListItem { Value = "الأربعاء", Text = "الأربعاء" },
        //     new SelectListItem { Value = "الخميس", Text = "الخميس" },
        //     new SelectListItem { Value = "الجمعة", Text = "الجمعة" }
        // };
        //         ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", specialization.DepartmentId);
        //         //ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", specialization.CourseId);
        //         return View(specialization);
        //     }


        //     [HttpPost]
        //     [ValidateAntiForgeryToken]
        //     public async Task<IActionResult> Edit(int id, [Bind("Id,Name,TeachingDays,CourseId,DepartmentId")] Specialization specialization)
        //     {
        //         if (id != specialization.Id)
        //         {
        //	return RedirectToAction(nameof(Index));
        //}

        //         if (ModelState.IsValid)
        //         {
        //             try
        //             {
        //                 _context.Update(specialization);
        //                 await _context.SaveChangesAsync();
        //             }
        //             catch (DbUpdateConcurrencyException)
        //             {
        //                 if (!SpecializationExists(specialization.Id))
        //                 {
        //                     return Json(new { success = true });
        //                 }
        //                 else
        //                 {
        //                     throw;
        //                 }
        //             }
        //             return Json(new { success = true });
        //         }
        //         ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", specialization.DepartmentId);
        //         //ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", specialization.CourseId);
        //         return View(specialization);
        //     }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var specialization = await _context.Specializations.FindAsync(id);
            if (specialization == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DaysOfWeek = new List<SelectListItem>
    {
        new SelectListItem { Value = "السبت", Text = "السبت" },
        new SelectListItem { Value = "الأحد", Text = "الأحد" },
        new SelectListItem { Value = "الإثنين", Text = "الإثنين" },
        new SelectListItem { Value = "الثلاثاء", Text = "الثلاثاء" },
        new SelectListItem { Value = "الأربعاء", Text = "الأربعاء" },
        new SelectListItem { Value = "الخميس", Text = "الخميس" },
        new SelectListItem { Value = "الجمعة", Text = "الجمعة" }
    };
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", specialization.DepartmentId);
            return View(specialization);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,TeachingDays,CourseId,DepartmentId")] Specialization specialization)
        {
            if (id != specialization.Id)
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(specialization);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SpecializationExists(specialization.Id))
                    {
                        return Json(new { success = false });
                    }
                    else
                    {
                        throw;
                    }
                }
                return Json(new { success = true });
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", specialization.DepartmentId);
            return View(specialization);
        }


        // GET: Specializations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var specialization = await _context.Specializations
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (specialization == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(specialization);
        }

        // POST: Specializations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var specialization = await _context.Specializations.FindAsync(id);
            if (specialization != null)
            {
                _context.Specializations.Remove(specialization);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SpecializationExists(int id)
        {
            return _context.Specializations.Any(e => e.Id == id);
        }
    }
}
