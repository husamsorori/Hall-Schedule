using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using hall_schuiling.Models;
using System.Net.Http;
using Microsoft.AspNetCore.Authorization;

namespace Hall_Schedule.Controllers
{
    [Authorize] // 🔹 يمنع الوصول لغير المسجلين

    public class FacultyMembersController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public FacultyMembersController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: FacultyMembers
        public async Task<IActionResult> Index()
        {
            return View(await _context.FacultyMembers.ToListAsync());
        }

        // GET: FacultyMembers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var facultyMember = await _context.FacultyMembers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facultyMember == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(facultyMember);
        }

        // GET: FacultyMembers/Create
        public IActionResult Create()
        {
            ViewBag.DaysOfWeek = new List<SelectListItem>
    {
        new SelectListItem { Value = "بكالوريوس", Text = "بكالوريوس" },
        new SelectListItem { Value = "ماجستير", Text = "ماجستير" },
        new SelectListItem { Value = "دكتورة", Text = "دكتورة" },
        new SelectListItem { Value = "بروفيسور", Text = "بروفيسور" },
       
    };
            return View();
        }

        // POST: FacultyMembers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Specialization,Phone,AcademicDegree,Email,Experience,WhatsAppNumber,userid,Cv")] FacultyMember facultyMember)
        {
            var file = HttpContext.Request.Form.Files;

            if (file.Count > 0 && file[0].Length > 0) // التأكد من أن هناك ملفاً وأنه ليس فارغًا
            {
                // تحديد المسار داخل wwwroot/imgs
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imgs");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder); // إنشاء المجلد إذا لم يكن موجودًا
                }

                // إنشاء اسم فريد للملف باستخدام GUID مع الاحتفاظ بالامتداد الأصلي
                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // حفظ الملف فعليًا على الخادم
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file[0].CopyToAsync(fileStream);
                }

                // حفظ المسار النسبي في قاعدة البيانات
                facultyMember.Cv = "imgs/" + uniqueFileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(facultyMember);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return View(facultyMember);
        }

        // GET: FacultyMembers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var facultyMember = await _context.FacultyMembers.FindAsync(id);
            if (facultyMember == null)
			{
				return RedirectToAction(nameof(Index));
			}
            ViewBag.DaysOfWeek = new List<SelectListItem>
    {
        new SelectListItem { Value = "بكالوريوس", Text = "بكالوريوس" },
        new SelectListItem { Value = "ماجستير", Text = "ماجستير" },
        new SelectListItem { Value = "دكتورة", Text = "دكتورة" },
        new SelectListItem { Value = "بروفيسور", Text = "بروفيسور" },

    };
            return View(facultyMember);
        }

        // POST: FacultyMembers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Specialization,Phone,AcademicDegree,Email,Experience,WhatsAppNumber,userid,Cv")] FacultyMember facultyMember)
        {

            if (id != facultyMember.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(facultyMember);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FacultyMemberExists(facultyMember.Id))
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
            return View(facultyMember);
        }

        // GET: FacultyMembers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var facultyMember = await _context.FacultyMembers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facultyMember == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(facultyMember);
        }

        // POST: FacultyMembers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var facultyMember = await _context.FacultyMembers.FindAsync(id);
            if (facultyMember != null)
            {
                _context.FacultyMembers.Remove(facultyMember);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FacultyMemberExists(int id)
        {
            return _context.FacultyMembers.Any(e => e.Id == id);
        }
    }
}
