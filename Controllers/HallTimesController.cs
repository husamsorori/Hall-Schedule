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
    public class HallTimesController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public HallTimesController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: HallTimes
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.HallTimes.Include(h => h.Hall);
            return View(await applicstionDbContext.ToListAsync());
        }

        // GET: HallTimes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}
                
            var hallTime = await _context.HallTimes
                .Include(h => h.Hall)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hallTime == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(hallTime);
        }

        // GET: HallTimes/Create
        public IActionResult Create()
        {
            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name");
            return View();
        }
 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<string> timeSlots, int hallId)
        {
            if (timeSlots == null || timeSlots.Count == 0)
            {
                ModelState.AddModelError("", "يرجى اختيار وقت واحد على الأقل");
                ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallId);
                return View();
            }

            if (ModelState.IsValid)
            {
                foreach (var timeSlot in timeSlots)
                {
                    var timeSlotParts = timeSlot.Split('-');
                    var day = timeSlotParts[0];
                    var startTime = timeSlotParts[1];
                    var endTime = timeSlotParts[2];

                    var hallTime = new HallTime
                    {
                        Day = day,
                        Time = $"{startTime}-{endTime}", // الوقت كسلسلة نصية
                        HallId = hallId
                    };

                    _context.Add(hallTime);
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallId);
            return View();
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(List<string> timeSlots, int hallId)
        //{
        //    if (timeSlots == null || timeSlots.Count == 0)
        //    {
        //        ModelState.AddModelError("", "يرجى اختيار وقت واحد على الأقل");
        //        ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallId);
        //        return View();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        var timeSlotsByDay = timeSlots
        //            .GroupBy(ts => ts.Split('-')[0]) // تجميع حسب اليوم
        //            .Select(g => new HallTime
        //            {
        //                Day = g.Key, // اليوم
        //                Time = string.Join(", ", g.Select(ts => ts.Split('-')[1] + "-" + ts.Split('-')[2])), // الأوقات
        //                HallId = hallId // معرف القاعة
        //            });

        //        foreach (var timeSlot in timeSlotsByDay)
        //        {
        //            _context.Add(timeSlot);
        //        }

        //        await _context.SaveChangesAsync();
        //        return Json(new { success = true });
        //    }

        //    ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallId);
        //    return View();
        //}

        public IActionResult Create2()
        {
            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create2(List<string> timeSlots, int hallId)
        {
            if (timeSlots == null || timeSlots.Count == 0)
            {
                ModelState.AddModelError("", "يرجى اختيار وقت واحد على الأقل");
                ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallId);
                return View();
            }

            if (ModelState.IsValid)
            {
                foreach (var timeSlot in timeSlots)
                {
                    var timeSlotParts = timeSlot.Split('-');
                    var day = timeSlotParts[0];
                    var startTime = timeSlotParts[1];
                    var endTime = timeSlotParts[2];

                    var hallTime = new HallTime
                    {
                        Day = day,
                        Time = $"{startTime}-{endTime}", // الوقت كسلسلة نصية
                        HallId = hallId
                    };

                    _context.Add(hallTime);
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallId);
            return View();
        }

        // POST: HallTimes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //     [HttpPost]
        //     [ValidateAntiForgeryToken]
        //     public async Task<IActionResult> Create([Bind("Id,Time,Day,HallId")] HallTime hallTime)
        //     {
        //         if (ModelState.IsValid)
        //         {
        //             _context.Add(hallTime);
        //             await _context.SaveChangesAsync();
        //             return RedirectToAction(nameof(Index));
        //         }
        //         ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Id", hallTime.HallId);
        //         return View(hallTime);
        //     }

        // GET: HallTimes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var hallTime = await _context.HallTimes.FindAsync(id);
            if (hallTime == null)
            {
                return RedirectToAction(nameof(Index));
            }
            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallTime.HallId);
            return View(hallTime);
        }

        // POST: HallTimes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Time,Day,HallId")] HallTime hallTime)
        {
            if (id != hallTime.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hallTime);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HallTimeExists(hallTime.Id))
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
            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Name", hallTime.HallId);
            return View(hallTime);
        }

        // GET: HallTimes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var hallTime = await _context.HallTimes
                .Include(h => h.Hall)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hallTime == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(hallTime);
        }

        // POST: HallTimes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hallTime = await _context.HallTimes.FindAsync(id);
            if (hallTime != null)
            {
                _context.HallTimes.Remove(hallTime);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HallTimeExists(int id)
        {
            return _context.HallTimes.Any(e => e.Id == id);
        }
    }
}
