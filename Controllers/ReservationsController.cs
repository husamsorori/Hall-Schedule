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
//    public class ReservationsController : Controller
//    {
//        private readonly ApplicstionDbContext _context;

//        public ReservationsController(ApplicstionDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Reservations
//        public async Task<IActionResult> Index()
//        {
//            var applicstionDbContext = _context.Reservations.Include(r => r.Group).Include(r => r.HallTime);
//            return View(await applicstionDbContext.ToListAsync());
//        }

//        // GET: Reservations/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var reservation = await _context.Reservations
//                .Include(r => r.Group)
//                .Include(r => r.HallTime)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (reservation == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(reservation);
//        }

//        // GET: Reservations/Create
//        public IActionResult Create()
//        {
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id");
//            ViewData["HallTimeId"] = new SelectList(_context.HallTimes, "Id", "Id");
//            return View();
//        }

//        // POST: Reservations/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,HallTimeId,GroupId")] Reservation reservation)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(reservation);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", reservation.GroupId);
//            ViewData["HallTimeId"] = new SelectList(_context.HallTimes, "Id", "Id", reservation.HallTimeId);
//            return View(reservation);
//        }

//        // GET: Reservations/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var reservation = await _context.Reservations.FindAsync(id);
//            if (reservation == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", reservation.GroupId);
//            ViewData["HallTimeId"] = new SelectList(_context.HallTimes, "Id", "Id", reservation.HallTimeId);
//            return View(reservation);
//        }

//        // POST: Reservations/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,HallTimeId,GroupId")] Reservation reservation)
//        {
//            if (id != reservation.Id)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(reservation);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!ReservationExists(reservation.Id))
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
//            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", reservation.GroupId);
//            ViewData["HallTimeId"] = new SelectList(_context.HallTimes, "Id", "Id", reservation.HallTimeId);
//            return View(reservation);
//        }

//        // GET: Reservations/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var reservation = await _context.Reservations
//                .Include(r => r.Group)
//                .Include(r => r.HallTime)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (reservation == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(reservation);
//        }

//        // POST: Reservations/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var reservation = await _context.Reservations.FindAsync(id);
//            if (reservation != null)
//            {
//                _context.Reservations.Remove(reservation);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool ReservationExists(int id)
//        {
//            return _context.Reservations.Any(e => e.Id == id);
//        }
//    }
//}
