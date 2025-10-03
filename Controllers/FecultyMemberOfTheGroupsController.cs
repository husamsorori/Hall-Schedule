using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using hall_schuiling.Models;

namespace Hall_Schedule.Controllers
{
    public class FecultyMemberOfTheGroupsController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public FecultyMemberOfTheGroupsController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: FecultyMemberOfTheGroups
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.FecultyMemberOfTheGroups.Include(f => f.FacultyMember).Include(f => f.Group);
            return View(await applicstionDbContext.ToListAsync());
        }

        // GET: FecultyMemberOfTheGroups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var fecultyMemberOfTheGroup = await _context.FecultyMemberOfTheGroups
                .Include(f => f.FacultyMember)
                .Include(f => f.Group)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fecultyMemberOfTheGroup == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(fecultyMemberOfTheGroup);
        }

        // GET: FecultyMemberOfTheGroups/Create
        public IActionResult Create()
        {
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Id");
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id");
            return View();
        }

        // POST: FecultyMemberOfTheGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FacultyMemberId,GroupId")] FecultyMemberOfTheGroup fecultyMemberOfTheGroup)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fecultyMemberOfTheGroup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Id", fecultyMemberOfTheGroup.FacultyMemberId);
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", fecultyMemberOfTheGroup.GroupId);
            return View(fecultyMemberOfTheGroup);
        }

        // GET: FecultyMemberOfTheGroups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var fecultyMemberOfTheGroup = await _context.FecultyMemberOfTheGroups.FindAsync(id);
            if (fecultyMemberOfTheGroup == null)
            {
				return RedirectToAction(nameof(Index));
			}
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Id", fecultyMemberOfTheGroup.FacultyMemberId);
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", fecultyMemberOfTheGroup.GroupId);
            return View(fecultyMemberOfTheGroup);
        }

        // POST: FecultyMemberOfTheGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FacultyMemberId,GroupId")] FecultyMemberOfTheGroup fecultyMemberOfTheGroup)
        {
            if (id != fecultyMemberOfTheGroup.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fecultyMemberOfTheGroup);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FecultyMemberOfTheGroupExists(fecultyMemberOfTheGroup.Id))
                    {
						return RedirectToAction(nameof(Index));
					}
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Id", fecultyMemberOfTheGroup.FacultyMemberId);
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", fecultyMemberOfTheGroup.GroupId);
            return View(fecultyMemberOfTheGroup);
        }

        // GET: FecultyMemberOfTheGroups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var fecultyMemberOfTheGroup = await _context.FecultyMemberOfTheGroups
                .Include(f => f.FacultyMember)
                .Include(f => f.Group)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fecultyMemberOfTheGroup == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(fecultyMemberOfTheGroup);
        }

        // POST: FecultyMemberOfTheGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fecultyMemberOfTheGroup = await _context.FecultyMemberOfTheGroups.FindAsync(id);
            if (fecultyMemberOfTheGroup != null)
            {
                _context.FecultyMemberOfTheGroups.Remove(fecultyMemberOfTheGroup);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FecultyMemberOfTheGroupExists(int id)
        {
            return _context.FecultyMemberOfTheGroups.Any(e => e.Id == id);
        }
    }
}
