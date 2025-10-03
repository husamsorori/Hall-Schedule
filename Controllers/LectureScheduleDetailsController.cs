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
//    public class LectureScheduleDetailsController : Controller
//    {
//        private readonly ApplicstionDbContext _context;

//        public LectureScheduleDetailsController(ApplicstionDbContext context)
//        {
//            _context = context;
//        }

//        // GET: LectureScheduleDetails
//        public async Task<IActionResult> Index()
//        {
//            var applicstionDbContext = _context.LectureScheduleDetailss.Include(l => l.Hall).Include(l => l.LectureSchedule);
//            return View(await applicstionDbContext.ToListAsync());
//        }

//        // GET: LectureScheduleDetails/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var lectureScheduleDetails = await _context.LectureScheduleDetailss
//                .Include(l => l.Hall)
//                .Include(l => l.LectureSchedule)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (lectureScheduleDetails == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(lectureScheduleDetails);
//        }

//        // GET: LectureScheduleDetails/Create
//        public IActionResult Create()
//        {
//            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Id");
//            ViewData["LectureScheduleId"] = new SelectList(_context.LectureSchedules, "Id", "Id");
//            return View();
//        }

//        // POST: LectureScheduleDetails/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,HallLocation,NumberOfStudent,Capacity,CourseDays,HallId,LectureScheduleId")] LectureScheduleDetails lectureScheduleDetails)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(lectureScheduleDetails);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Id", lectureScheduleDetails.HallId);
//            ViewData["LectureScheduleId"] = new SelectList(_context.LectureSchedules, "Id", "Id", lectureScheduleDetails.LectureScheduleId);
//            return View(lectureScheduleDetails);
//        }

//        // GET: LectureScheduleDetails/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var lectureScheduleDetails = await _context.LectureScheduleDetailss.FindAsync(id);
//            if (lectureScheduleDetails == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}
//            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Id", lectureScheduleDetails.HallId);
//            ViewData["LectureScheduleId"] = new SelectList(_context.LectureSchedules, "Id", "Id", lectureScheduleDetails.LectureScheduleId);
//            return View(lectureScheduleDetails);
//        }

//        // POST: LectureScheduleDetails/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,HallLocation,NumberOfStudent,Capacity,CourseDays,HallId,LectureScheduleId")] LectureScheduleDetails lectureScheduleDetails)
//        {
//            if (id != lectureScheduleDetails.Id)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(lectureScheduleDetails);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!LectureScheduleDetailsExists(lectureScheduleDetails.Id))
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
//            ViewData["HallId"] = new SelectList(_context.Halls, "Id", "Id", lectureScheduleDetails.HallId);
//            ViewData["LectureScheduleId"] = new SelectList(_context.LectureSchedules, "Id", "Id", lectureScheduleDetails.LectureScheduleId);
//            return View(lectureScheduleDetails);
//        }

//        // GET: LectureScheduleDetails/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var lectureScheduleDetails = await _context.LectureScheduleDetailss
//                .Include(l => l.Hall)
//                .Include(l => l.LectureSchedule)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (lectureScheduleDetails == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(lectureScheduleDetails);
//        }

//        // POST: LectureScheduleDetails/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var lectureScheduleDetails = await _context.LectureScheduleDetailss.FindAsync(id);
//            if (lectureScheduleDetails != null)
//            {
//                _context.LectureScheduleDetailss.Remove(lectureScheduleDetails);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool LectureScheduleDetailsExists(int id)
//        {
//            return _context.LectureScheduleDetailss.Any(e => e.Id == id);
//        }
//    }
//}
