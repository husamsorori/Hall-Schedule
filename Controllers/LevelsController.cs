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
//    public class LevelsController : Controller
//    {
//        private readonly ApplicstionDbContext _context;

//        public LevelsController(ApplicstionDbContext context)
//        {
//            _context = context;
//        }

//        // GET: Levels
//        public async Task<IActionResult> Index()
//        {
//            var applicstionDbContext = _context.Levels.Include(l => l.Specialization);
//            return View(await applicstionDbContext.ToListAsync());
//        }

//        // GET: Levels/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var level = await _context.Levels
//                .Include(l => l.Specialization)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (level == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(level);
//        }

//        // GET: Levels/Create
//        public IActionResult Create()
//        {
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id");
//            return View();
//        }

//        // POST: Levels/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,Name,SpecializationId")] Level level)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(level);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id", level.SpecializationId);
//            return View(level);
//        }

//        // GET: Levels/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var level = await _context.Levels.FindAsync(id);
//            if (level == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id", level.SpecializationId);
//            return View(level);
//        }

//        // POST: Levels/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,SpecializationId")] Level level)
//        {
//            if (id != level.Id)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(level);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!LevelExists(level.Id))
//                    {
//						return RedirectToAction(nameof(Index)); return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Id", level.SpecializationId);
//            return View(level);
//        }

//        // GET: Levels/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            var level = await _context.Levels
//                .Include(l => l.Specialization)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (level == null)
//            {
//				return RedirectToAction(nameof(Index));
//			}

//            return View(level);
//        }

//        // POST: Levels/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var level = await _context.Levels.FindAsync(id);
//            if (level != null)
//            {
//                _context.Levels.Remove(level);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool LevelExists(int id)
//        {
//            return _context.Levels.Any(e => e.Id == id);
//        }
//    }
//}
