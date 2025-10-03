using DocumentFormat.OpenXml.InkML;
using Hall_Schedule.Data;
using hall_schuiling.Models;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Table = iText.Layout.Element.Table;
using Hall_Schedule.Services;
using Hall_Schedule.Models;
using System.Linq;

//Install-Package itext7

public class ScheduleController : Controller
{
    private readonly ApplicstionDbContext _context;
    private readonly GeneticAlgorithmService _geneticAlgorithmService;

    public ScheduleController(ApplicstionDbContext context, GeneticAlgorithmService geneticAlgorithmService)
    {
        _context = context;
        _geneticAlgorithmService = geneticAlgorithmService;
    }

    public async Task<IActionResult> Index()
    {
        // جلب البيانات من قاعدة البيانات
        var halls = await _context.Halls.Include(h => h.HallTimes).ToListAsync();
        var courses = await _context.Courses.Include(c => c.Cource_Teachers).ToListAsync();
        var facultyMembers = await _context.FacultyMembers.Include(f => f.FacultyMembersTimes).ToListAsync();

        // إنشاء الجدول الزمني
        var schedule = new List<ScheduledLecture>();

        foreach (var hall in halls)
        {
            foreach (var hallTime in hall.HallTimes)
            {
                foreach (var course in courses)
                {
                    foreach (var teacher in facultyMembers)
                    {
                        // منطق مطابقة (يمكنك تعديله حسب الحاجة)
                        var scheduledLecture = new ScheduledLecture
                        {
                            Course = course,
                            Professor = teacher,
                            Room = hall,
                            TimeSlot = new HallTime
                            {
                                Day = hallTime.Day,
                                Time = hallTime.Time // هنا يتم استخدام النطاق كاملاً
                            }
                        };
                        schedule.Add(scheduledLecture);
                    }
                }
            }
        }

        return View(schedule);
    }

    public async Task<IActionResult> GetCoursesBySpecialization(int specializationId)
    {
        var courses = await _context.Courses
            .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId))
            .Select(c => new
            {
                CourseName = c.Name,
                Teachers = c.Cource_Teachers.Select(ct => ct.FacultyMember.Name).ToList()
            })
            .ToListAsync();

        return View(courses);
    }

    // GET: Schedule/Schedule
    public async Task<IActionResult> Schedule(int specializationId, int Student_count, string courseIds, string FacultyMemberIds, string WeekDays)
    {
        try
        {
            // التحقق من وجود البيانات المطلوبة
            if (string.IsNullOrEmpty(courseIds) || string.IsNullOrEmpty(FacultyMemberIds) || string.IsNullOrEmpty(WeekDays))
            {
                return NotFound("لم يتم تحديد البيانات المطلوبة.");
            }

            // تحويل courseIds إلى قائمة أعداد صحيحة
            var courseIdsList = courseIds.Split(',')
                .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToList();

            // تحويل FacultyMemberIds إلى قائمة أعداد صحيحة
            var facultyMemberIdsList = FacultyMemberIds.Split(',')
                .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToList();

            // تحويل WeekDays إلى قائمة أيام
            var days = WeekDays.Split(',').ToList();

            // جلب المقررات المحددة
            var courseIdsString = string.Join(",", courseIdsList);
            var courses = await _context.Courses
                .FromSqlRaw($"SELECT * FROM Courses WHERE Id IN ({courseIdsString})")
                .AsNoTracking()
                .ToListAsync();

            // جلب الدكاترة المحددين
            var facultyMemberIdsString = string.Join(",", facultyMemberIdsList);
            var facultyMembers = await _context.FacultyMembers
                .FromSqlRaw($"SELECT * FROM FacultyMembers WHERE Id IN ({facultyMemberIdsString})")
                .Include(fm => fm.FacultyMembersTimes)
                .AsNoTracking()
                .ToListAsync();

            // جلب العلاقة بين المقررات والدكاترة
            var courseTeachers = await _context.Cource_Teachers
                .FromSqlRaw($@"
                SELECT * FROM Cource_Teachers 
                WHERE CourseId IN ({courseIdsString}) 
                AND FacultyMemberId IN ({facultyMemberIdsString})")
                .Include(ct => ct.Course)
                .Include(ct => ct.FacultyMember)
                .AsNoTracking()
                .ToListAsync();

            // جلب القاعات المتاحة
            var halls = await _context.Halls
                .FromSqlRaw($"SELECT * FROM Halls WHERE capacity >= {Student_count} AND Type = 'قاعة'")
                .Include(h => h.HallTimes)
                .AsNoTracking()
                .ToListAsync();

            // تصفية القاعات التي لا تحتوي على أوقات متاحة
            var availableHalls = halls.Where(h => h.HallTimes != null && h.HallTimes.Count > 0).ToList();
            var unavailableHalls = halls.Except(availableHalls).ToList();

            // إضافة القاعات غير المتاحة إلى ViewBag
            ViewBag.UnavailableHalls = unavailableHalls;

            // التحقق من وجود البيانات
            if (courses == null || courses.Count == 0 ||
                availableHalls == null || availableHalls.Count == 0 ||
                facultyMembers == null || facultyMembers.Count == 0 ||
                courseTeachers == null || courseTeachers.Count == 0 ||
                days == null || days.Count == 0)
            {
                throw new InvalidOperationException("البيانات المطلوبة غير متوفرة.");
            }

            // استخدام الخوارزمية الجينية لإنشاء الجدول الزمني
            var schedule = _geneticAlgorithmService.GenerateSchedule(courses, availableHalls, facultyMembers, courseTeachers, days, Student_count);

            // تحويل النتائج إلى CourseScheduleViewModel
            var scheduleViewModels = schedule
                .GroupBy(s => s.Course.Name)
                .Select(g => new CourseScheduleViewModel
                {
                    CourseName = g.Key,
                    Teachers = g.Select(s => new TeacherScheduleViewModel
                    {
                        TeacherName = s.Professor.Name,
                        Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
                    }).ToList(),
                    Halls = g.Select(s => new HallScheduleViewModel
                    {
                        HallName = s.Room.Name,
                        Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
                    }).ToList(),
                    CourseHours = g.First().Course.TheoreticalHours // عدد ساعات المقرر
                })
                .ToList();

            return View(scheduleViewModels);
        }
        catch (Exception ex)
        {
            ViewBag.ErrorMessage = "حدث خطأ أثناء معالجة الطلب.";
            ViewBag.ErrorDetails = ex.Message;
            return View(new List<CourseScheduleViewModel>());
        }
    }    //public async Task<IActionResult> Schedule(int specializationId, int Student_count, string courseIds, string FacultyMemberIds, string WeekDays)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(courseIds) || string.IsNullOrEmpty(FacultyMemberIds) || string.IsNullOrEmpty(WeekDays))
    //        {
    //            return NotFound("لم يتم تحديد البيانات المطلوبة.");
    //        }

    //        // تحويل courseIds إلى قائمة أعداد صحيحة
    //        var courseIdsList = courseIds.Split(',')
    //            .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
    //            .Where(id => id.HasValue)
    //            .Select(id => id.Value)
    //            .ToList();

    //        // تحويل FacultyMemberIds إلى قائمة أعداد صحيحة
    //        var facultyMemberIdsList = FacultyMemberIds.Split(',')
    //            .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
    //            .Where(id => id.HasValue)
    //            .Select(id => id.Value)
    //            .ToList();

    //        // تحويل WeekDays إلى قائمة أيام
    //        var days = WeekDays.Split(',').ToList();

    //        // جلب المقررات المحددة باستخدام استعلام SQL مباشر
    //        var courseIdsString = string.Join(",", courseIdsList);
    //        var courses = await _context.Courses
    //            .FromSqlRaw($"SELECT * FROM Courses WHERE Id IN ({courseIdsString})")
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب الدكاترة المحددين باستخدام استعلام SQL مباشر
    //        var facultyMemberIdsString = string.Join(",", facultyMemberIdsList);
    //        var facultyMembers = await _context.FacultyMembers
    //            .FromSqlRaw($"SELECT * FROM FacultyMembers WHERE Id IN ({facultyMemberIdsString})")
    //            .Include(fm => fm.FacultyMembersTimes)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب العلاقة بين المقررات والدكاترة من الجدول الوسيط باستخدام استعلام SQL مباشر
    //        var courseTeachers = await _context.Cource_Teachers
    //            .FromSqlRaw($@"
    //            SELECT * FROM Cource_Teachers 
    //            WHERE CourseId IN ({courseIdsString}) 
    //            AND FacultyMemberId IN ({facultyMemberIdsString})")
    //            .Include(ct => ct.Course)
    //            .Include(ct => ct.FacultyMember)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب القاعات المتاحة باستخدام استعلام SQL مباشر
    //        var halls = await _context.Halls
    //            .FromSqlRaw($"SELECT * FROM Halls WHERE capacity >= {Student_count} AND Type = 'قاعة'")
    //            .Include(h => h.HallTimes)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // استخدام الخوارزمية الجينية لإنشاء الجدول الزمني
    //        var schedule = _geneticAlgorithmService.GenerateSchedule(courses, halls, facultyMembers, courseTeachers, days, Student_count);

    //        // تحويل النتائج إلى CourseScheduleViewModel
    //        var scheduleViewModels = schedule
    //            .GroupBy(s => s.Course.Name)
    //            .Select(g => new CourseScheduleViewModel
    //            {
    //                CourseName = g.Key,
    //                Teachers = g.Select(s => new TeacherScheduleViewModel
    //                {
    //                    TeacherName = s.Professor.Name,
    //                    Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
    //                }).ToList(),
    //                Halls = g.Select(s => new HallScheduleViewModel
    //                {
    //                    HallName = s.Room.Name,
    //                    Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
    //                }).ToList(),
    //                CourseHours = g.First().Course.TheoreticalHours // عدد ساعات المقرر
    //            })
    //            .ToList();

    //        return View(scheduleViewModels);
    //    }
    //    catch (Exception ex)
    //    {
    //        ViewBag.ErrorMessage = "حدث خطأ أثناء معالجة الطلب.";
    //        ViewBag.ErrorDetails = ex.Message;
    //        ViewBag.StackTrace = ex.StackTrace;

    //        return View(new List<CourseScheduleViewModel>());
    //    }
    //}








    //    public async Task<IActionResult> Schedule(int specializationId, int Student_count, string courseIds, string FacultyMemberIds, string WeekDays)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(courseIds) || string.IsNullOrEmpty(FacultyMemberIds) || string.IsNullOrEmpty(WeekDays))
    //        {
    //            return NotFound("لم يتم تحديد البيانات المطلوبة.");
    //        }

    //        // تحويل courseIds إلى قائمة أعداد صحيحة
    //        var courseIdsList = courseIds.Split(',')
    //            .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
    //            .Where(id => id.HasValue)
    //            .Select(id => id.Value)
    //            .ToList();

    //        // تحويل FacultyMemberIds إلى قائمة أعداد صحيحة
    //        var facultyMemberIdsList = FacultyMemberIds.Split(',')
    //            .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
    //            .Where(id => id.HasValue)
    //            .Select(id => id.Value)
    //            .ToList();

    //        // تحويل WeekDays إلى قائمة أيام
    //        var days = WeekDays.Split(',').ToList();

    //        // جلب المقررات المحددة باستخدام استعلام SQL مباشر
    //        var courseIdsString = string.Join(",", courseIdsList);
    //        var courses = await _context.Courses
    //            .FromSqlRaw($"SELECT * FROM Courses WHERE Id IN ({courseIdsString})")
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب الدكاترة المحددين باستخدام استعلام SQL مباشر
    //        var facultyMemberIdsString = string.Join(",", facultyMemberIdsList);
    //        var facultyMembers = await _context.FacultyMembers
    //            .FromSqlRaw($"SELECT * FROM FacultyMembers WHERE Id IN ({facultyMemberIdsString})")
    //            .Include(fm => fm.FacultyMembersTimes)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب العلاقة بين المقررات والدكاترة من الجدول الوسيط باستخدام استعلام SQL مباشر
    //        var courseTeachers = await _context.Cource_Teachers
    //            .FromSqlRaw($@"
    //                SELECT * FROM Cource_Teachers 
    //                WHERE CourseId IN ({courseIdsString}) 
    //                AND FacultyMemberId IN ({facultyMemberIdsString})")
    //            .Include(ct => ct.Course)
    //            .Include(ct => ct.FacultyMember)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب القاعات المتاحة باستخدام استعلام SQL مباشر
    //        var halls = await _context.Halls
    //            .FromSqlRaw($"SELECT * FROM Halls WHERE capacity >= {Student_count} AND Type = 'قاعة'")
    //            .Include(h => h.HallTimes)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // استخدام الخوارزمية الجينية لإنشاء الجدول الزمني
    //        var schedule = _geneticAlgorithmService.GenerateSchedule(courses, halls, facultyMembers, courseTeachers, days, Student_count);

    //        // تحويل النتائج إلى CourseScheduleViewModel
    //        var scheduleViewModels = schedule
    //            .GroupBy(s => s.Course.Name)
    //            .Select(g => new CourseScheduleViewModel
    //            {
    //                CourseName = g.Key,
    //                Teachers = g.Select(s => new TeacherScheduleViewModel
    //                {
    //                    TeacherName = s.Professor.Name,
    //                    Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
    //                }).ToList(),
    //                Halls = g.Select(s => new HallScheduleViewModel
    //                {
    //                    HallName = s.Room.Name,
    //                    Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
    //                }).ToList(),
    //                CourseHours = g.First().Course.TheoreticalHours // عدد ساعات المقرر
    //            })
    //            .ToList();

    //        return View(scheduleViewModels);
    //    }
    //    catch (Exception ex)
    //    {
    //        ViewBag.ErrorMessage = "حدث خطأ أثناء معالجة الطلب.";
    //        ViewBag.ErrorDetails = ex.Message;
    //        ViewBag.StackTrace = ex.StackTrace;

    //        return View(new List<CourseScheduleViewModel>());
    //    }
    //}
    //public async Task<IActionResult> Schedule(int specializationId, int Student_count, string courseIds, string FacultyMemberIds, string WeekDays)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(courseIds) || string.IsNullOrEmpty(FacultyMemberIds) || string.IsNullOrEmpty(WeekDays))
    //        {
    //            return NotFound("لم يتم تحديد البيانات المطلوبة.");
    //        }

    //        // تحويل courseIds إلى قائمة أعداد صحيحة
    //        var courseIdsList = courseIds.Split(',')
    //            .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
    //            .Where(id => id.HasValue)
    //            .Select(id => id.Value)
    //            .ToList();

    //        // تحويل FacultyMemberIds إلى قائمة أعداد صحيحة
    //        var facultyMemberIdsList = FacultyMemberIds.Split(',')
    //            .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
    //            .Where(id => id.HasValue)
    //            .Select(id => id.Value)
    //            .ToList();

    //        // تحويل WeekDays إلى قائمة أيام
    //        var days = WeekDays.Split(',').ToList();

    //        // جلب المقررات المحددة باستخدام استعلام SQL مباشر
    //        var courseIdsString = string.Join(",", courseIdsList);
    //        var courses = await _context.Courses
    //            .FromSqlRaw($"SELECT * FROM Courses WHERE Id IN ({courseIdsString})")
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب الدكاترة المحددين باستخدام استعلام SQL مباشر
    //        var facultyMemberIdsString = string.Join(",", facultyMemberIdsList);
    //        var facultyMembers = await _context.FacultyMembers
    //            .FromSqlRaw($"SELECT * FROM FacultyMembers WHERE Id IN ({facultyMemberIdsString})")
    //            .Include(fm => fm.FacultyMembersTimes)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // جلب القاعات المتاحة باستخدام استعلام SQL مباشر
    //        var halls = await _context.Halls
    //            .FromSqlRaw($"SELECT * FROM Halls WHERE capacity >= {Student_count}")
    //            .Include(h => h.HallTimes)
    //            .AsNoTracking()
    //            .ToListAsync();

    //        // استخدام الخوارزمية الجينية لإنشاء الجدول الزمني
    //        var schedule = _geneticAlgorithmService.GenerateSchedule(courses, halls, facultyMembers, days, Student_count);

    //        // تحويل النتائج إلى CourseScheduleViewModel
    //        var scheduleViewModels = schedule
    //            .GroupBy(s => s.Course.Name)
    //            .Select(g => new CourseScheduleViewModel
    //            {
    //                CourseName = g.Key,
    //                Teachers = g.Select(s => new TeacherScheduleViewModel
    //                {
    //                    TeacherName = s.Professor.Name,
    //                    Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
    //                }).ToList(),
    //                Halls = g.Select(s => new HallScheduleViewModel
    //                {
    //                    HallName = s.Room.Name,
    //                    Times = new List<string> { $"{s.TimeSlot.Day} - {s.TimeSlot.Time}" }
    //                }).ToList(),
    //                CourseHours = g.First().Course.TheoreticalHours // عدد ساعات المقرر
    //            })
    //            .ToList();

    //        return View(scheduleViewModels);
    //    }
    //    catch (Exception ex)
    //    {
    //        ViewBag.ErrorMessage = "حدث خطأ أثناء معالجة الطلب.";
    //        ViewBag.ErrorDetails = ex.Message;
    //        ViewBag.StackTrace = ex.StackTrace;

    //        return View(new List<CourseScheduleViewModel>());
    //    }
    //}

    // ... باقي الكود

    public async Task<IActionResult> ExportToPdf()
    {
        // جلب البيانات من قاعدة البيانات
        var halls = await _context.Halls.Include(h => h.HallTimes).ToListAsync();
        var courses = await _context.Courses.Include(c => c.Cource_Teachers).ToListAsync();
        var facultyMembers = await _context.FacultyMembers.Include(f => f.FacultyMembersTimes).ToListAsync();

        // إنشاء الجدول الزمني
        var schedule = new List<ScheduledLecture>();

        foreach (var hall in halls)
        {
            foreach (var hallTime in hall.HallTimes)
            {
                foreach (var course in courses)
                {
                    foreach (var teacher in facultyMembers)
                    {
                        var scheduledLecture = new ScheduledLecture
                        {
                            Course = course,
                            Professor = teacher,
                            Room = hall,
                            TimeSlot = new HallTime
                            {
                                Day = hallTime.Day,
                                Time = hallTime.Time
                            }
                        };
                        schedule.Add(scheduledLecture);
                    }
                }
            }
        }

        // إنشاء ملف PDF
        using (var memoryStream = new MemoryStream())
        {
            var writer = new PdfWriter(memoryStream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            // إضافة عنوان
            document.Add(new Paragraph("جدول المحاضرات").SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER).SetFontSize(20));

            // إنشاء الجدول
            var pdfTable = new Table(new float[] { 1, 2, 2, 2 }); // تعديل الأعمدة حسب الحاجة

            // إضافة رؤوس الجدول
            pdfTable.AddHeaderCell("اليوم");
            pdfTable.AddHeaderCell("وقت");
            pdfTable.AddHeaderCell("المقرر");
            pdfTable.AddHeaderCell("الدكتور");

            // تعريف الأيام المتاحة من HallTime
            var daysOfWeek = schedule.Select(l => l.TimeSlot.Day).Distinct().ToList();
            // تعريف الأوقات المتاحة من HallTime
            var timeSlots = schedule.Select(l => l.TimeSlot.Time).Distinct().ToList();

            // إضافة البيانات إلى الجدول
            foreach (var day in daysOfWeek)
            {
                foreach (var time in timeSlots)
                {
                    var lecture = schedule.FirstOrDefault(l => l.TimeSlot.Day == day && l.TimeSlot.Time == time);

                    if (lecture != null)
                    {
                        pdfTable.AddCell(lecture.TimeSlot.Day);
                        pdfTable.AddCell(lecture.TimeSlot.Time);
                        pdfTable.AddCell(lecture.Course.Name);
                        pdfTable.AddCell(lecture.Professor.Name);
                    }
                    else
                    {
                        pdfTable.AddCell(day);
                        pdfTable.AddCell(time);
                        pdfTable.AddCell("-");
                        pdfTable.AddCell("-");
                    }
                }
            }

            document.Add(pdfTable);
            document.Close();

            var fileBytes = memoryStream.ToArray();
            return File(fileBytes, "application/pdf", "جدول_المحاضرات.pdf");
        }
    }


}





//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.Linq;

//public class ScheduleController : Controller
//{
//    public IActionResult Index()
//{
//    // قائمة الدكاترة مع الأوقات المتاحة
//    var professors = new List<LectureScheduler.Professor>
//    {
//        new LectureScheduler.Professor { Id = 1, Name = "د. أحمد", AvailableTimes = new List<LectureScheduler.TimeSlot>
//        {
//            new LectureScheduler.TimeSlot { Id = 1, Day = "الأحد", StartTime = "08:00", EndTime = "10:00" },
//            new LectureScheduler.TimeSlot { Id = 2, Day = "الثلاثاء", StartTime = "10:00", EndTime = "12:00" }
//        }},
//        new LectureScheduler.Professor { Id = 2, Name = "د. خالد", AvailableTimes = new List<LectureScheduler.TimeSlot>
//        {
//            new LectureScheduler.TimeSlot { Id = 3, Day = "الإثنين", StartTime = "08:00", EndTime = "10:00" },
//            new LectureScheduler.TimeSlot { Id = 4, Day = "الأربعاء", StartTime = "12:00", EndTime = "14:00" }
//        }},
//        new LectureScheduler.Professor { Id = 3, Name = "د. سمير", AvailableTimes = new List<LectureScheduler.TimeSlot>
//        {
//            new LectureScheduler.TimeSlot { Id = 5, Day = "الخميس", StartTime = "14:00", EndTime = "16:00" }
//        }}
//    };

//    // قائمة القاعات مع الأوقات المتاحة
//    var rooms = new List<LectureScheduler.Room>
//    {
//        new LectureScheduler.Room { Id = 1, Name = "قاعة 101", Capacity = 50, AvailableTimes = new List<LectureScheduler.TimeSlot>
//        {
//            new LectureScheduler.TimeSlot { Id = 1, Day = "الأحد", StartTime = "08:00", EndTime = "10:00" },
//            new LectureScheduler.TimeSlot { Id = 3, Day = "الإثنين", StartTime = "08:00", EndTime = "10:00" }
//        }},
//        new LectureScheduler.Room { Id = 2, Name = "قاعة 102", Capacity = 40, AvailableTimes = new List<LectureScheduler.TimeSlot>
//        {
//            new LectureScheduler.TimeSlot { Id = 2, Day = "الثلاثاء", StartTime = "10:00", EndTime = "12:00" },
//            new LectureScheduler.TimeSlot { Id = 4, Day = "الأربعاء", StartTime = "12:00", EndTime = "14:00" }
//        }},
//        new LectureScheduler.Room { Id = 3, Name = "قاعة 103", Capacity = 30, AvailableTimes = new List<LectureScheduler.TimeSlot>
//        {
//            new LectureScheduler.TimeSlot { Id = 5, Day = "الخميس", StartTime = "14:00", EndTime = "16:00" }
//        }}
//    };

//    // قائمة المقررات مع عدد الطلاب
//    var courses = new List<LectureScheduler.Course>
//    {
//        new LectureScheduler.Course { Id = 1, Name = "البرمجة 1", ProfessorId = 1, StudentCount = 30 },
//        new LectureScheduler.Course { Id = 2, Name = "الرياضيات", ProfessorId = 2, StudentCount = 40 },
//        new LectureScheduler.Course { Id = 3, Name = "شبكات الحاسوب", ProfessorId = 3, StudentCount = 25 }
//    };

//    // استدعاء دالة الجدولة لاختبار النتائج
//    var scheduledLectures = LectureScheduler.GenerateSchedule(courses, professors, rooms);

//    return View(scheduledLectures);
//}

//}
