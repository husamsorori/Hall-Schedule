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
    public class FacultyMembersTimesController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public FacultyMembersTimesController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: FacultyMembersTimes
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.FacultyMembersTimes.Include(f => f.FacultyMember);
            return View(await applicstionDbContext.ToListAsync());
        }

        // GET: FacultyMembersTimes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var facultyMembersTime = await _context.FacultyMembersTimes
                .Include(f => f.FacultyMember)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facultyMembersTime == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(facultyMembersTime);
        }

        // GET: FacultyMembersTimes/Create
        public IActionResult Create()
        {
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name");
            return View();
        }

        public IActionResult Create2()
        {
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name");
            return View();
        }
        // POST: FacultyMembersTimes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.


        //public IActionResult Create()
        //{
        //    ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name");
        //    return View();
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<string> timeSlots, List<string> timeSlots2, int facultyMemberId)
        {
            var selectedTimeSlots = timeSlots ?? timeSlots2;

            if (selectedTimeSlots == null || selectedTimeSlots.Count == 0)
            {
                ModelState.AddModelError("", "يرجى اختيار وقت واحد على الأقل");
                ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name", facultyMemberId);
                return View();
            }

            if (ModelState.IsValid)
            {
                foreach (var timeSlot in selectedTimeSlots)
                {
                    var timeSlotParts = timeSlot.Split('-');
                    var day = timeSlotParts[0]; // اليوم
                    var startTime = timeSlotParts[1]; // وقت البداية
                    var endTime = timeSlotParts[2]; // وقت النهاية

                    var facultyMemberTime = new FacultyMembersTime
                    {
                        Days = day, // اليوم
                        NumberOfHour = $"{startTime}-{endTime}", // الفترة الزمنية
                        FacultyMemberId = facultyMemberId // معرف العضو
                    };

                    _context.Add(facultyMemberTime);
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            // إعادة تهيئة ViewData في حالة الخطأ
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name", facultyMemberId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create2(List<string> timeSlots, List<string> timeSlots2, int facultyMemberId)
        {
            var selectedTimeSlots = timeSlots ?? timeSlots2;

            if (selectedTimeSlots == null || selectedTimeSlots.Count == 0)
            {
                ModelState.AddModelError("", "يرجى اختيار وقت واحد على الأقل");
                ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name", facultyMemberId);
                return View();
            }

            if (ModelState.IsValid)
            {
                foreach (var timeSlot in selectedTimeSlots)
                {
                    var timeSlotParts = timeSlot.Split('-');
                    var day = timeSlotParts[0]; // اليوم
                    var startTime = timeSlotParts[1]; // وقت البداية
                    var endTime = timeSlotParts[2]; // وقت النهاية

                    var facultyMemberTime = new FacultyMembersTime
                    {
                        Days = day, // اليوم
                        NumberOfHour = $"{startTime}-{endTime}", // الفترة الزمنية
                        FacultyMemberId = facultyMemberId // معرف العضو
                    };

                    _context.Add(facultyMemberTime);
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            // إعادة تهيئة ViewData في حالة الخطأ
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name", facultyMemberId);
            return View();
        }


        //public async Task<IActionResult> Create([Bind("Id,NumberOfHour,Days,FacultyMemberId")] FacultyMembersTime facultyMembersTime)


        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(facultyMembersTime);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "NumberOfHour", facultyMembersTime.FacultyMemberId);
        //    return View(facultyMembersTime);
        //}

        // GET: FacultyMembersTimes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var facultyMembersTime = await _context.FacultyMembersTimes.FindAsync(id);
            if (facultyMembersTime == null)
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

            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "Name", facultyMembersTime.FacultyMemberId);
            return View(facultyMembersTime);
        }

        // POST: FacultyMembersTimes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NumberOfHour,Days,FacultyMemberId")] FacultyMembersTime facultyMembersTime)
        {
            if (id != facultyMembersTime.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(facultyMembersTime);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FacultyMembersTimeExists(facultyMembersTime.Id))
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
            ViewData["FacultyMemberId"] = new SelectList(_context.FacultyMembers, "Id", "NumberOfHour", facultyMembersTime.FacultyMemberId);
            return View(facultyMembersTime);
        }

        // GET: FacultyMembersTimes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var facultyMembersTime = await _context.FacultyMembersTimes
                .Include(f => f.FacultyMember)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facultyMembersTime == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(facultyMembersTime);
        }

        // POST: FacultyMembersTimes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var facultyMembersTime = await _context.FacultyMembersTimes.FindAsync(id);
            if (facultyMembersTime != null)
            {
                _context.FacultyMembersTimes.Remove(facultyMembersTime);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FacultyMembersTimeExists(int id)
        {
            return _context.FacultyMembersTimes.Any(e => e.Id == id);
        }
    }
}
