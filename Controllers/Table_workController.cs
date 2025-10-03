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

namespace Hall_Schedule.Controllers
{
    public class Table_workController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public Table_workController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Table_work
        public async Task<IActionResult> Index()
        {
            var tableWorks = await _context.Table_Works
                .Include(tw => tw.Table_work_Halls) // تضمين Table_work_Halls
                    .ThenInclude(twh => twh.Hall)   // تضمين القاعة المرتبطة
                .Include(tw => tw.Table_work_Halls) // تضمين Table_work_Halls
                    .ThenInclude(twh => twh.Course) // تضمين المقرر المرتبط
                .ToListAsync();

            return View(tableWorks);
        }


        //public async Task<IActionResult> Index()
        //{
        //    return View(await _context.Table_Works.ToListAsync());
        //}

        // GET: Table_work/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table_work = await _context.Table_Works
                .FirstOrDefaultAsync(m => m.Id == id);
            if (table_work == null)
            {
                return NotFound();
            }

            return View(table_work);
        }

        // GET: Table_work/Create
        public IActionResult Create()
        {
            var model = new Table_work
            {
                Count_student = 0,
                Count_Grop = 0
            };

            // إرسال القاعات والمقررات للاختيار
            ViewData["Halls"] = new SelectList(_context.Halls, "Id", "Name");
            ViewData["Courses"] = new SelectList(_context.Courses, "Id", "Name");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Count_student,Count_Grop,SelectedHalls,SelectedCources")] Table_work tableWork)
        {
            if (ModelState.IsValid)
            {
                // إضافة الجدول إلى قاعدة البيانات
                _context.Add(tableWork);
                await _context.SaveChangesAsync();

                // إضافة القاعات والمقررات المرتبطة بالجدول عبر الجدول الوسيط
                if (tableWork.SelectedHalls != null && tableWork.SelectedCources != null)
                {
                    foreach (var hallId in tableWork.SelectedHalls)
                    {
                        foreach (var courseId in tableWork.SelectedCources)
                        {
                            var tableWorkHall = new Table_work_Hall
                            {
                                Table_workId = tableWork.Id,
                                HallId = hallId,
                                CourseId = courseId
                            };
                            _context.Table_Work_Halls.Add(tableWorkHall);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                return Json(new { success = true }); // إرجاع نجاح العملية
            }

            // إعادة إرسال البيانات للنموذج في حالة وجود أخطاء
            ViewData["Halls"] = new SelectList(_context.Halls, "Id", "Name", tableWork.SelectedHalls);
            ViewData["Courses"] = new SelectList(_context.Courses, "Id", "Name", tableWork.SelectedCources);
            return PartialView("Create", tableWork);
        }









        public IActionResult Schedule(string courseIds, string hallIds)
        {
            // تحويل القيم المرسلة إلى قوائم
            var courseIdList = courseIds.Split(',').Select(int.Parse).ToList();
            var hallIdList = hallIds.Split(',').Select(int.Parse).ToList();

            List<ScheduleViewModel> schedule = new List<ScheduleViewModel>();

            // تعريف daysOfWeek و timeSlots كقوائم عامة
            var daysOfWeek = new List<string>();
            var timeSlots = new List<string>();

            // تتبع القاعات المشغولة في كل وقت
            var occupiedHalls = new Dictionary<string, HashSet<string>>();

            foreach (var courseId in courseIdList)
            {
                // جلب المقرر
                var course = _context.Courses.FirstOrDefault(c => c.Id == courseId);
                if (course == null) continue;

                // جلب قائمة الدكاترة المرتبطين بالمقرر
                var facultyMembers = _context.Cource_Teachers
                    .Where(ct => ct.CourseId == courseId)
                    .Select(ct => ct.FacultyMember)
                    .ToList();

                foreach (var hallId in hallIdList)
                {
                    // جلب القاعة
                    var hall = _context.Halls.FirstOrDefault(h => h.Id == hallId);
                    if (hall == null) continue;

                    // جلب أوقات القاعة المحددة
                    var hallTimes = _context.HallTimes
                        .Where(ht => ht.HallId == hallId)
                        .ToList();

                    // إضافة الأيام والأوقات إلى القوائم العامة
                    daysOfWeek.AddRange(hallTimes.Select(ht => ht.Day).Distinct());
                    timeSlots.AddRange(hallTimes.Select(ht => ht.Time).Distinct());

                    foreach (var faculty in facultyMembers)
                    {
                        if (faculty != null)
                        {
                            // جلب أوقات الدكتور
                            var facultyTimes = _context.FacultyMembersTimes
                                .Where(ft => ft.FacultyMemberId == faculty.Id)
                                .ToList();

                            // البحث عن توافق بين أوقات الدكتور وأوقات القاعة
                            foreach (var hallTime in hallTimes)
                            {
                                var matchingTime = facultyTimes.FirstOrDefault(ft => ft.Days == hallTime.Day && ft.NumberOfHour == hallTime.Time);

                                if (matchingTime != null)
                                {
                                    // التحقق من أن القاعة غير مشغولة في هذا الوقت
                                    var timeKey = $"{hallTime.Day} - {hallTime.Time}";
                                    if (!occupiedHalls.ContainsKey(timeKey))
                                    {
                                        occupiedHalls[timeKey] = new HashSet<string>();
                                    }

                                    if (!occupiedHalls[timeKey].Contains(hallId.ToString()))
                                    {
                                        // إضافة الجدول الزمني للقائمة
                                        schedule.Add(new ScheduleViewModel
                                        {
                                            Day = hallTime.Day,
                                            Time = hallTime.Time,
                                            CourseName = course.Name,
                                            HallName = hall.Name,
                                            FacultyName = faculty.Name
                                        });

                                        // إضافة القاعة إلى مجموعة القاعات المشغولة لهذا الوقت
                                        occupiedHalls[timeKey].Add(hallId.ToString());
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // إزالة التكرارات من القوائم
            daysOfWeek = daysOfWeek.Distinct().ToList();
            timeSlots = timeSlots.Distinct().ToList();

            // تمرير الأيام والأوقات إلى ViewBag
            ViewBag.DaysOfWeek = daysOfWeek;
            ViewBag.TimeSlots = timeSlots;

            return View(schedule);
        }






        //public IActionResult Schedule(string courseIds, string hallIds)
        //{
        //    // تحويل القيم المرسلة إلى قوائم
        //    var courseIdList = courseIds.Split(',').Select(int.Parse).ToList();
        //    var hallIdList = hallIds.Split(',').Select(int.Parse).ToList();

        //    List<ScheduleViewModel> schedule = new List<ScheduleViewModel>();

        //    // تعريف daysOfWeek و timeSlots كقوائم عامة
        //    var daysOfWeek = new List<string>();
        //    var timeSlots = new List<string>();

        //    foreach (var courseId in courseIdList)
        //    {
        //        foreach (var hallId in hallIdList)
        //        {
        //            // جلب قائمة الدكاترة المرتبطين بالمقرر
        //            var facultyMembers = _context.Cource_Teachers
        //                .Where(ct => ct.CourseId == courseId)
        //                .Select(ct => ct.FacultyMember)
        //                .ToList();

        //            // جلب أوقات القاعة المحددة
        //            var hallTimes = _context.HallTimes
        //                .Where(ht => ht.HallId == hallId)
        //                .ToList();

        //            // إضافة الأيام والأوقات إلى القوائم العامة
        //            daysOfWeek.AddRange(hallTimes.Select(ht => ht.Day).Distinct());
        //            timeSlots.AddRange(hallTimes.Select(ht => ht.Time).Distinct());

        //            foreach (var faculty in facultyMembers)
        //            {
        //                if (faculty != null)
        //                {
        //                    // جلب أوقات الدكتور
        //                    var facultyTimes = _context.FacultyMembersTimes
        //                        .Where(ft => ft.FacultyMemberId == faculty.Id)
        //                        .ToList();

        //                    // البحث عن توافق بين أوقات الدكتور وأوقات القاعة
        //                    foreach (var hallTime in hallTimes)
        //                    {
        //                        var matchingTime = facultyTimes.FirstOrDefault(ft => ft.Days == hallTime.Day && ft.NumberOfHour == hallTime.Time);

        //                        if (matchingTime != null)
        //                        {
        //                            // إضافة الجدول الزمني للقائمة
        //                            schedule.Add(new ScheduleViewModel
        //                            {
        //                                Day = hallTime.Day,
        //                                Time = hallTime.Time,
        //                                CourseName = _context.Courses.FirstOrDefault(c => c.Id == courseId)?.Name,
        //                                HallName = _context.Halls.FirstOrDefault(h => h.Id == hallId)?.Name,
        //                                FacultyName = faculty.Name
        //                            });
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    // إزالة التكرارات من القوائم
        //    daysOfWeek = daysOfWeek.Distinct().ToList();
        //    timeSlots = timeSlots.Distinct().ToList();

        //    // تمرير الأيام والأوقات إلى ViewBag
        //    ViewBag.DaysOfWeek = daysOfWeek;
        //    ViewBag.TimeSlots = timeSlots;

        //    return View(schedule);
        //}




        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table_work = await _context.Table_Works.FindAsync(id);
            if (table_work == null)
            {
                return NotFound();
            }
            return View(table_work);
        }

        // POST: Table_work/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Count_student,Count_Grop,SelectedHalls,SelectedCources")] Table_work table_work)
        {
            if (id != table_work.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(table_work);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Table_workExists(table_work.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(table_work);
        }

        // GET: Table_work/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table_work = await _context.Table_Works
                .FirstOrDefaultAsync(m => m.Id == id);
            if (table_work == null)
            {
                return NotFound();
            }

            return View(table_work);
        }

        // POST: Table_work/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var table_work = await _context.Table_Works.FindAsync(id);
            if (table_work != null)
            {
                _context.Table_Works.Remove(table_work);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Table_workExists(int id)
        {
            return _context.Table_Works.Any(e => e.Id == id);
        }
    }
}
