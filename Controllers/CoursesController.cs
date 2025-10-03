using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using hall_schuiling.Models;
using Hall_Schedule.Models;
using Microsoft.AspNetCore.Authorization;

namespace Hall_Schedule.Controllers
{
    [Authorize]
    public class CoursesController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public CoursesController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Specializ_courses) 
                    .ThenInclude(sc => sc.Specializations).Include(c => c.Cource_Teachers)
                    .ThenInclude(sc => sc.FacultyMember)
                .ToListAsync();

            return View(courses); 
        }

        public IActionResult Create()
        {
            var model = new Course
            {
                Color = "#000000"
            };

            // إرسال التخصصات للاختيار
            ViewData["Specializations"] = new SelectList(_context.Specializations, "Id", "Name");
            ViewData["FacultyMembers"] = new SelectList(_context.FacultyMembers, "Id", "Name");

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Code,Color,TheoreticalHours,PracticalHours,SelectedSpecializations,SelectedFacultyMember")] Course course)
        {
            if (ModelState.IsValid)
            {
                // إضافة المقرر إلى قاعدة البيانات
                _context.Add(course);
                await _context.SaveChangesAsync();

                // إضافة التخصصات المرتبطة بالمقرر عبر الجدول الوسيط
                if (course.SelectedSpecializations != null)
                {
                    foreach (var specializationId in course.SelectedSpecializations)
                    {
                        var specializCourse = new Specializ_course
                        {
                            CourseId = course.Id,
                            SpecializationId = specializationId
                        };
                        _context.Specializ_Courses.Add(specializCourse);
                    }
                    await _context.SaveChangesAsync();
                }

                // إضافة الدكاترة المرتبطين بالمقرر عبر الجدول الوسيط
                if (course.SelectedFacultyMember != null)
                {
                    foreach (var facultyId in course.SelectedFacultyMember)
                    {
                        var facultyCourse = new Cource_Teacher
                        {
                            CourseId = course.Id,
                            FacultyMemberId = facultyId
                        };
                        _context.Cource_Teachers.Add(facultyCourse);
                    }
                    await _context.SaveChangesAsync();
                }

                return Json(new { success = true }); // إرجاع نجاح العملية
            }

            // إعادة إرسال البيانات للنموذج في حالة وجود أخطاء
            ViewData["Specializations"] = new SelectList(_context.Specializations, "Id", "Name", course.SelectedSpecializations);
            ViewData["FacultyMembers"] = new SelectList(_context.FacultyMembers, "Id", "Name", course.SelectedFacultyMember);
            return PartialView("Create", course);
        }


      


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
				return RedirectToAction(nameof(Index));
			}
            ViewData["Specializations"] = new SelectList(_context.Specializations, "Id", "Name");
            ViewData["FacultyMembers"] = new SelectList(_context.FacultyMembers, "Id", "Name", course.SelectedFacultyMember);

            return View(course);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Code,Color,TheoreticalHours,PracticalHours,SelectedSpecializations,SelectedFacultyMember")] Course course)
        {
            if (id != course.Id)
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingCourse = await _context.Courses
                        .Include(c => c.Specializ_courses)
                        .Include(c => c.Cource_Teachers)
                        .FirstOrDefaultAsync(c => c.Id == id);

                    if (existingCourse == null)
                    {
                        return Json(new { success = false, message = "المقرر غير موجود" });
                    }

                    // ** معالجة التخصصات **
                    if (course.SelectedSpecializations != null && course.SelectedSpecializations.Any())
                    {
                        var existingSpecializations = existingCourse.Specializ_courses.ToList();
                        _context.Specializ_Courses.RemoveRange(existingSpecializations);

                        foreach (var specializationId in course.SelectedSpecializations)
                        {
                            var specializCourse = new Specializ_course
                            {
                                CourseId = course.Id,
                                SpecializationId = specializationId
                            };
                            _context.Specializ_Courses.Add(specializCourse);
                        }
                    }
                    else
                    {
                        // ** الاحتفاظ بالتخصصات الحالية إن لم يتم الإرسال **
                        course.SelectedSpecializations = existingCourse.Specializ_courses
                            .Select(s => s.SpecializationId)
                            .ToList();
                    }

                    // ** معالجة الدكاترة **
                    if (course.SelectedFacultyMember != null && course.SelectedFacultyMember.Any())
                    {
                        var existingFaculty = existingCourse.Cource_Teachers.ToList();
                        var newFacultyIds = course.SelectedFacultyMember;

                        var removedFaculty = existingFaculty
                            .Where(ft => !newFacultyIds.Contains(ft.FacultyMemberId.GetValueOrDefault()))
                            .ToList();
                        _context.Cource_Teachers.RemoveRange(removedFaculty);

                        var existingFacultyIds = existingFaculty.Select(ft => ft.FacultyMemberId.GetValueOrDefault()).ToList();
                        foreach (var facultyId in newFacultyIds.Except(existingFacultyIds))
                        {
                            var facultyCourse = new Cource_Teacher
                            {
                                CourseId = course.Id,
                                FacultyMemberId = facultyId
                            };
                            _context.Cource_Teachers.Add(facultyCourse);
                        }
                    }
                    else
                    {
                        // ** الاحتفاظ بالدكاترة الحاليين إن لم يتم الإرسال **
                        course.SelectedFacultyMember = existingCourse.Cource_Teachers
                            .Select(ft => ft.FacultyMemberId.GetValueOrDefault())
                            .ToList();
                    }

                    _context.Entry(existingCourse).CurrentValues.SetValues(course);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.Id))
                    {
                        return Json(new { success = false, message = "المقرر غير موجود" });
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // ** إعادة تحميل القيم في حالة الخطأ **
            ViewData["Specializations"] = new SelectList(_context.Specializations, "Id", "Name", course.SelectedSpecializations);
            ViewData["FacultyMembers"] = new SelectList(_context.FacultyMembers, "Id", "Name", course.SelectedFacultyMember);

            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var course = await _context.Courses
                
                .FirstOrDefaultAsync(m => m.Id == id);
            if (course == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
    }
}
