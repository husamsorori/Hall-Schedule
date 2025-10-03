//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using Hall_Schedule.Data;
//using hall_schuiling.Models;

//namespace Hall_Schedule.Controllers
//{
//    public class SpecializationDaysController : Controller
//    {
//        private readonly ApplicstionDbContext _context;

//        public SpecializationDaysController(ApplicstionDbContext context)
//        {
//            _context = context;
//        }

//        // GET: SpecializationDays
//        public async Task<IActionResult> Index()
//        {
//            var applicstionDbContext = _context.SpecializationDays.Include(s => s.Specialization);
//            return View(await applicstionDbContext.ToListAsync());
//        }

//        // GET: SpecializationDays/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var specializationDay = await _context.SpecializationDays
//                .Include(s => s.Specialization)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (specializationDay == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(specializationDay);
//        }

//        // GET: SpecializationDays/Create
//        public IActionResult Create()
//        {
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id");
//            return View();
//        }

//        // POST: SpecializationDays/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,DayNumber,DayName,HallName,SpecializationId")] SpecializationDay specializationDay)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(specializationDay);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id", specializationDay.SpecializationId);
//            return View(specializationDay);
//        }

//        // GET: SpecializationDays/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var specializationDay = await _context.SpecializationDays.FindAsync(id);
//            if (specializationDay == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id", specializationDay.SpecializationId);
//            return View(specializationDay);
//        }

//        // POST: SpecializationDays/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,DayNumber,DayName,HallName,SpecializationId")] SpecializationDay specializationDay)
//        {
//            if (id != specializationDay.Id)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(specializationDay);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!SpecializationDayExists(specializationDay.Id))
//                    {
//						return RedirectToAction(nameof(Index));
//					}
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id", specializationDay.SpecializationId);
//            return View(specializationDay);
//        }

//        // GET: SpecializationDays/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var specializationDay = await _context.SpecializationDays
//                .Include(s => s.Specialization)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (specializationDay == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(specializationDay);
//        }

//        // POST: SpecializationDays/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var specializationDay = await _context.SpecializationDays.FindAsync(id);
//            if (specializationDay != null)
//            {
//                _context.SpecializationDays.Remove(specializationDay);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool SpecializationDayExists(int id)
//        {
//            return _context.SpecializationDays.Any(e => e.Id == id);
//        }
//    }
//}
