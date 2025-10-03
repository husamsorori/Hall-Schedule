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
//    public class LectureSchedulesController : Controller
//    {
//        private readonly ApplicstionDbContext _context;

//        public LectureSchedulesController(ApplicstionDbContext context)
//        {
//            _context = context;
//        }

//        // GET: LectureSchedules
//        public async Task<IActionResult> Index()
//        {
//            var applicstionDbContext = _context.LectureSchedules.Include(l => l.Group);
//            return View(await applicstionDbContext.ToListAsync());
//        }

//        // GET: LectureSchedules/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
// return RedirectToAction(nameof(Index));
//            }

//            var lectureSchedule = await _context.LectureSchedules
//                .Include(l => l.Group)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (lectureSchedule == null)
//            {
// return RedirectToAction(nameof(Index));
//            }

//            return View(lectureSchedule);
//        }

//        // GET: LectureSchedules/Create
//        public IActionResult Create()
//        {
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id");
//            return View();
//        }

//        // POST: LectureSchedules/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,Name,HallName,HallAddress,CourseName,FacultymemberName,Day,GroupId")] LectureSchedule lectureSchedule)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(lectureSchedule);
//                await _context.SaveChangesAsync();
//                return Json(new { success = true });
//            }
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", lectureSchedule.GroupId);
//            return View(lectureSchedule);
//        }

//        // GET: LectureSchedules/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var lectureSchedule = await _context.LectureSchedules.FindAsync(id);
//            if (lectureSchedule == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", lectureSchedule.GroupId);
//            return View(lectureSchedule);
//        }

//        // POST: LectureSchedules/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,HallName,HallAddress,CourseName,FacultymemberName,Day,GroupId")] LectureSchedule lectureSchedule)
//        {
//            if (id != lectureSchedule.Id)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(lectureSchedule);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!LectureScheduleExists(lectureSchedule.Id))
//                    {
//                        return Json(new { success = true });
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return Json(new { success = true });
//            }
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", lectureSchedule.GroupId);
//            return View(lectureSchedule);
//        }

//        // GET: LectureSchedules/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var lectureSchedule = await _context.LectureSchedules
//                .Include(l => l.Group)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (lectureSchedule == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(lectureSchedule);
//        }

//        // POST: LectureSchedules/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var lectureSchedule = await _context.LectureSchedules.FindAsync(id);
//            if (lectureSchedule != null)
//            {
//                _context.LectureSchedules.Remove(lectureSchedule);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool LectureScheduleExists(int id)
//        {
//            return _context.LectureSchedules.Any(e => e.Id == id);
//        }
//    }
//}
