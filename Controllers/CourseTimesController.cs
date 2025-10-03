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
//    public class CourseTimesController : Controller
//    {
//        private readonly ApplicstionDbContext _context;

//        public CourseTimesController(ApplicstionDbContext context)
//        {
//            _context = context;
//        }

//        // GET: CourseTimes
//        public async Task<IActionResult> Index()
//        {
//            var applicstionDbContext = _context.CourseTimes.Include(c => c.Course);
//            return View(await applicstionDbContext.ToListAsync());
//        }

//        // GET: CourseTimes/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//			{
//				return RedirectToAction(nameof(Index));
//			}

//            var courseTime = await _context.CourseTimes
//                .Include(c => c.Course)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (courseTime == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(courseTime);
//        }

//        // GET: CourseTimes/Create
//        public IActionResult Create()
//        {
//            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "TimeInHours");
//            return View();
//        }

//        // POST: CourseTimes/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,TimeInHours,Day,CourseId")] CourseTime courseTime)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(courseTime);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "TimeInHours", courseTime.CourseId);
//            return View(courseTime);
//        }

//        // GET: CourseTimes/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var courseTime = await _context.CourseTimes.FindAsync(id);
//            if (courseTime == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}
//            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "TimeInHours", courseTime.CourseId);
//            return View(courseTime);
//        }

//        // POST: CourseTimes/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,TimeInHours,Day,CourseId")] CourseTime courseTime)
//        {
//            if (id != courseTime.Id)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(courseTime);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!CourseTimeExists(courseTime.Id))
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
//            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "TimeInHours", courseTime.CourseId);
//            return View(courseTime);
//        }

//        // GET: CourseTimes/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var courseTime = await _context.CourseTimes
//                .Include(c => c.Course)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (courseTime == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(courseTime);
//        }

//        // POST: CourseTimes/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var courseTime = await _context.CourseTimes.FindAsync(id);
//            if (courseTime != null)
//            {
//                _context.CourseTimes.Remove(courseTime);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool CourseTimeExists(int id)
//        {
//            return _context.CourseTimes.Any(e => e.Id == id);
//        }
//    }
//}
