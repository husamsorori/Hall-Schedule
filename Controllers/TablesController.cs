using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using Hall_Schedule.Models;

namespace Hall_Schedule.Controllers
{
    public class TablesController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public TablesController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Tables
        public async Task<IActionResult> Index()
        {
            return View(await _context.Table.ToListAsync());
        } 
        public async Task<IActionResult> ViewTable()
        {
            return View(await _context.Table.ToListAsync());
        }

        // GET: Tables/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table = await _context.Table
                .FirstOrDefaultAsync(m => m.Id == id);
            if (table == null)
            {
                return NotFound();
            }

            return View(table);
        }

        //[HttpGet]
        //public async Task<IActionResult> GetCoursesBySpecialization(int specializationId)
        //{
        //    Console.WriteLine("Received Specialization ID: " + specializationId);

        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId))
        //        .Select(c => new { id = c.Id, name = c.Name })
        //        .ToListAsync();

        //    return Json(courses);
        //}

       // public async Task<IActionResult> Schedule(int specializationId, string courseIds)
       // {
       //     try
       //     {
       //         if (string.IsNullOrEmpty(courseIds))
       //         {
       //             return NotFound("لم يتم تحديد أي مقررات.");
       //         }

       //         // تحويل courseIds إلى قائمة أعداد صحيحة
       //         var courseIdsList = courseIds.Split(',')
       //             .Select(id => int.TryParse(id, out var result) ? result : (int?)null)
       //             .Where(id => id.HasValue)
       //             .Select(id => id.Value)
       //             .ToList();

       //         if (courseIdsList.Count == 0)
       //         {
       //             return NotFound("لم يتم تحديد أي مقررات صالحة.");
       //         }

       //         // تحويل القائمة إلى سلسلة نصية مفصولة بفواصل
       //         var courseIdsString = string.Join(",", courseIdsList);

       //         // قائمة لتخزين الجدول الزمني
       //         List<CourseScheduleViewModel> courseViewModels = new List<CourseScheduleViewModel>();

       //         // تتبع القاعات المشغولة في كل وقت
       //         var occupiedHalls = new Dictionary<string, HashSet<string>>();

       //         // استعلام SQL خام لجلب البيانات
       //         var query = @"
       //-- إنشاء جدول مؤقت لتخزين القيم المفصولة بفواصل
       //DECLARE @TempTable TABLE (Value INT);

       //-- تحليل السلسلة النصية وإدخال القيم في الجدول المؤقت
       //DECLARE @CommaPosition INT;
       //WHILE LEN({0}) > 0
       //BEGIN
       //    SET @CommaPosition = CHARINDEX(',', {0});
       //    IF @CommaPosition > 0
       //    BEGIN
       //        INSERT INTO @TempTable (Value) VALUES (CAST(SUBSTRING({0}, 1, @CommaPosition - 1) AS INT));
       //        SET {0} = SUBSTRING({0}, @CommaPosition + 1, LEN({0}) - @CommaPosition);
       //    END
       //    ELSE
       //    BEGIN
       //        INSERT INTO @TempTable (Value) VALUES (CAST({0} AS INT));
       //        SET {0} = '';
       //    END
       //END;

       //-- استعلام البيانات باستخدام الجدول المؤقت
       //SELECT 
       //    c.Name AS CourseName,
       //    fm.Name AS TeacherName,
       //    ft.Days AS Day,
       //    ft.NumberOfHour AS Time,
       //    h.Name AS HallName
       //FROM Courses c
       //JOIN Cource_Teachers ct ON c.Id = ct.CourseId
       //JOIN FacultyMembers fm ON ct.FacultyMemberId = fm.Id
       //JOIN FacultyMembersTimes ft ON fm.Id = ft.FacultyMemberId
       //JOIN HallTimes ht ON ft.Days = ht.Day AND ft.NumberOfHour = ht.Time
       //JOIN Halls h ON ht.HallId = h.Id
       //WHERE c.Id IN (SELECT Value FROM @TempTable) AND EXISTS (
       //    SELECT 1 FROM Specializ_courses sc 
       //    WHERE sc.CourseId = c.Id AND sc.SpecializationId = {1}
       //)";

       //         // تنفيذ الاستعلام
       //         var results = await _context.Database
       //             .SqlQueryRaw<CourseScheduleResult>($"{query}", courseIdsString, specializationId)
       //             .ToListAsync();

       //         // تحويل النتائج إلى CourseScheduleViewModel
       //         foreach (var result in results)
       //         {
       //             var courseViewModel = courseViewModels.FirstOrDefault(c => c.CourseName == result.CourseName);
       //             if (courseViewModel == null)
       //             {
       //                 courseViewModel = new CourseScheduleViewModel
       //                 {
       //                     CourseName = result.CourseName,
       //                     Teachers = new List<TeacherScheduleViewModel>(),
       //                     Halls = new List<HallScheduleViewModel>()
       //                 };
       //                 courseViewModels.Add(courseViewModel);
       //             }

       //             var teacher = courseViewModel.Teachers.FirstOrDefault(t => t.TeacherName == result.TeacherName);
       //             if (teacher == null)
       //             {
       //                 teacher = new TeacherScheduleViewModel
       //                 {
       //                     TeacherName = result.TeacherName,
       //                     Times = new List<string>()
       //                 };
       //                 courseViewModel.Teachers.Add(teacher);
       //             }

       //             var hall = courseViewModel.Halls.FirstOrDefault(h => h.HallName == result.HallName);
       //             if (hall == null)
       //             {
       //                 hall = new HallScheduleViewModel
       //                 {
       //                     HallName = result.HallName,
       //                     Times = new List<string>()
       //                 };
       //                 courseViewModel.Halls.Add(hall);
       //             }

       //             var time = $"{result.Day} - {result.Time}";
       //             if (!teacher.Times.Contains(time))
       //             {
       //                 teacher.Times.Add(time);
       //             }

       //             if (!hall.Times.Contains(time))
       //             {
       //                 hall.Times.Add(time);
       //             }
       //         }

       //         // ترتيب الدكاترة تصاعديًا بناءً على عدد الأوقات المتاحة لكل دكتور
       //         foreach (var course in courseViewModels)
       //         {
       //             course.Teachers = course.Teachers
       //                 .OrderBy(t => t.Times.Count) // فرز حسب عدد الأوقات من الأقل إلى الأكثر
       //                 .ToList();

       //             foreach (var teacher in course.Teachers)
       //             {
       //                 foreach (var time in teacher.Times)
       //                 {
       //                     var timeParts = time.Split(" - ");
       //                     var day = timeParts[0];
       //                     var hour = timeParts[1];

       //                     foreach (var hall in course.Halls.ToList())
       //                     {
       //                         if (!occupiedHalls.ContainsKey(time))
       //                         {
       //                             occupiedHalls[time] = new HashSet<string>();
       //                         }

       //                         // التحقق مما إذا كانت القاعة مشغولة مسبقًا أم لا
       //                         if (!occupiedHalls[time].Contains(hall.HallName))
       //                         {
       //                             // إضافة القاعة إلى القاعات المشغولة في هذا الوقت
       //                             occupiedHalls[time].Add(hall.HallName);

       //                             // إبقاء القاعة مرئية للدكتور الحالي
       //                             break; // بمجرد تخصيص القاعة، لا نبحث عن قاعات أخرى لهذا الدكتور
       //                         }
       //                     }
       //                 }
       //             }
       //         }

       //         // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
       //         if (courseViewModels.Count == 0)
       //         {
       //             Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
       //         }

       //         return View(courseViewModels);
       //     }
       //     catch (Exception ex)
       //     {
       //         // عرض تفاصيل الخطأ في نفس الصفحة
       //         ViewBag.ErrorMessage = "حدث خطأ أثناء معالجة الطلب.";
       //         ViewBag.ErrorDetails = ex.Message; // رسالة الخطأ
       //         ViewBag.StackTrace = ex.StackTrace; // تفاصيل أكثر عن مكان حدوث الخطأ

       //         // يمكنك أيضًا تسجيل الخطأ في السجل (Log)
       //         Console.WriteLine($"حدث خطأ: {ex.Message}");
       //         Console.WriteLine($"تفاصيل الخطأ: {ex.StackTrace}");

       //         // إرجاع نفس الصفحة مع عرض الخطأ
       //         return View(new List<CourseScheduleViewModel>());
       //     }
       // }

        // نموذج لنتيجة الاستعلام
        public class CourseScheduleResult
        {
            public string CourseName { get; set; }
            public string TeacherName { get; set; }
            public string Day { get; set; }
            public string Time { get; set; }
            public string HallName { get; set; }
        }







                   

        //public async Task<IActionResult> Schedule(int specializationId)
        //{
        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId)) // يظل هذا الشرط للمقررات والدكاترة
        //        .Select(c => new CourseScheduleViewModel
        //        {
        //            CourseName = c.Name,
        //            Teachers = c.Cource_Teachers.Select(ct => new TeacherScheduleViewModel
        //            {
        //                TeacherName = ct.FacultyMember.Name,
        //                Times = ct.FacultyMember.FacultyMembersTimes
        //                    .Select(ft => $"{ft.Days} - {ft.NumberOfHour}")
        //                    .ToList()
        //            }).ToList(),
        //            // جلب القاعات المتاحة التي تتطابق مع وقت الدكتور فقط
        //            Halls = _context.Halls
        //                .Where(h => h.HallTimes
        //                    .Any(ht => c.Cource_Teachers
        //                        .Any(ct => ct.FacultyMember.FacultyMembersTimes
        //                            .Any(ft => ft.Days == ht.Day && ft.NumberOfHour == ht.Time))) // مقارنة اليوم والوقت
        //                )
        //                .Select(h => new HallScheduleViewModel
        //                {
        //                    HallName = h.Name,
        //                    Times = h.HallTimes
        //                        .Where(ht => c.Cource_Teachers
        //                            .Any(ct => ct.FacultyMember.FacultyMembersTimes
        //                                .Any(ft => ft.Days == ht.Day && ft.NumberOfHour == ht.Time))) // مقارنة اليوم والوقت
        //                        .Select(ht => $"{ht.Day} - {ht.Time}")
        //                        .ToList()
        //                })
        //                .ToList()
        //        })
        //        .ToListAsync();

        //    // تتبع القاعات المشغولة في كل وقت
        //    // تتبع القاعات المشغولة في كل وقت
        //    var occupiedHalls = new Dictionary<string, HashSet<string>>();

        //    // ترتيب الدكاترة تصاعديًا بناءً على عدد الأوقات المتاحة لكل دكتور
        //    foreach (var course in courses)
        //    {
        //        course.Teachers = course.Teachers
        //            .OrderBy(t => t.Times.Count) // فرز حسب عدد الأوقات من الأقل إلى الأكثر
        //            .ToList();

        //        foreach (var teacher in course.Teachers)
        //        {
        //            foreach (var time in teacher.Times)
        //            {
        //                var timeParts = time.Split(" - ");
        //                var day = timeParts[0];
        //                var hour = timeParts[1];

        //                foreach (var hall in course.Halls.ToList())
        //                {
        //                    if (!occupiedHalls.ContainsKey(time))
        //                    {
        //                        occupiedHalls[time] = new HashSet<string>();
        //                    }

        //                    // التحقق مما إذا كانت القاعة مشغولة مسبقًا أم لا
        //                    if (!occupiedHalls[time].Contains(hall.HallName))
        //                    {
        //                        // إضافة القاعة إلى القاعات المشغولة في هذا الوقت
        //                        occupiedHalls[time].Add(hall.HallName);

        //                        // إبقاء القاعة مرئية للدكتور الحالي
        //                        break; // بمجرد تخصيص القاعة، لا نبحث عن قاعات أخرى لهذا الدكتور
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
        //    if (courses.Count == 0)
        //    {
        //        Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
        //    }

        //    return View(courses);
        //}





        // public async Task<IActionResult> Schedule(int specializationId)
        //{
        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId)) // يظل هذا الشرط للمقررات والدكاترة
        //        .Select(c => new CourseScheduleViewModel
        //        {
        //            CourseName = c.Name,
        //            Teachers = c.Cource_Teachers.Select(ct => new TeacherScheduleViewModel
        //            {
        //                TeacherName = ct.FacultyMember.Name,
        //                Times = ct.FacultyMember.FacultyMembersTimes
        //                    .Select(ft => $"{ft.Days} - {ft.NumberOfHour}")
        //                    .ToList()
        //            }).ToList(),
        //            // جلب القاعات المتاحة التي تتطابق مع وقت الدكتور فقط
        //            Halls = _context.Halls
        //                .Where(h => h.HallTimes
        //                    .Any(ht => c.Cource_Teachers
        //                        .Any(ct => ct.FacultyMember.FacultyMembersTimes
        //                            .Any(ft => ft.Days == ht.Day && ft.NumberOfHour == ht.Time))) // مقارنة اليوم والوقت
        //                )
        //                .Select(h => new HallScheduleViewModel
        //                {
        //                    HallName = h.Name,
        //                    Times = h.HallTimes
        //                        .Where(ht => c.Cource_Teachers
        //                            .Any(ct => ct.FacultyMember.FacultyMembersTimes
        //                                .Any(ft => ft.Days == ht.Day && ft.NumberOfHour == ht.Time))) // مقارنة اليوم والوقت
        //                        .Select(ht => $"{ht.Day} - {ht.Time}")
        //                        .ToList()
        //                })
        //                .ToList()
        //        })
        //        .ToListAsync();

        //    // تتبع القاعات المشغولة في كل وقت
        //    var occupiedHalls = new Dictionary<string, HashSet<string>>();

        //    // مسح الأوقات المتاحة لكل قاعة وتخزين القاعات المشغولة
        //    foreach (var course in courses)
        //    {
        //        foreach (var teacher in course.Teachers)
        //        {
        //            foreach (var time in teacher.Times)
        //            {
        //                // استخراج اليوم والوقت
        //                var timeParts = time.Split(" - ");
        //                var day = timeParts[0];
        //                var hour = timeParts[1];

        //                // تحقق من القاعات المتاحة في هذا الوقت
        //                foreach (var hall in course.Halls.ToList()) // تأكد من استخدام .ToList() لتجنب التكرار أثناء التعديل
        //                {
        //                    var availableTimes = new List<string>(hall.Times); // أنشئ نسخة من الأوقات المتاحة

        //                    foreach (var hallTime in availableTimes)
        //                    {
        //                        // إذا كانت القاعة مشغولة في هذا الوقت
        //                        if (hallTime == time)
        //                        {
        //                            // إذا كانت القاعة مشغولة بالفعل في هذا الوقت
        //                            if (!occupiedHalls.ContainsKey(time))
        //                            {
        //                                occupiedHalls[time] = new HashSet<string>();
        //                            }

        //                            // إذا كانت القاعة مشغولة بالفعل، لا نعرضها للدكتور هذا
        //                            if (occupiedHalls[time].Contains(hall.HallName))
        //                            {
        //                                // إزالة القاعة من قائمة الأوقات المتاحة
        //                                hall.Times.Remove(hallTime); // في هذه الحالة سيتم تعديل نسخة الأوقات المتاحة
        //                            }
        //                            else
        //                            {
        //                                // إضافة القاعة إلى مجموعة القاعات المشغولة لهذا الوقت
        //                                occupiedHalls[time].Add(hall.HallName);
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
        //    if (courses.Count == 0)
        //    {
        //        Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
        //    }

        //    return View(courses);
        //}


        //عرض القاعات حسب وقت الدكتور
        //public async Task<IActionResult> Schedule(int specializationId)
        //{
        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId)) // يظل هذا الشرط للمقررات والدكاترة
        //        .Select(c => new CourseScheduleViewModel
        //        {
        //            CourseName = c.Name,
        //            Teachers = c.Cource_Teachers.Select(ct => new TeacherScheduleViewModel
        //            {
        //                TeacherName = ct.FacultyMember.Name,
        //                Times = ct.FacultyMember.FacultyMembersTimes
        //                    .Select(ft => $"{ft.Days} - {ft.NumberOfHour}")
        //                    .ToList()
        //            }).ToList(),
        //            // جلب القاعات التي تتطابق أوقات الدكتور معها
        //            Halls = _context.Halls
        //                .Where(h => h.HallTimes.Any(ht =>
        //                    c.Cource_Teachers.Any(ct =>
        //                        ct.FacultyMember.FacultyMembersTimes
        //                            .Any(ft => ft.Days == ht.Day && ft.NumberOfHour == ht.Time))) // مقارنة اليوم والوقت
        //                )
        //                .Select(h => new HallScheduleViewModel
        //                {
        //                    HallName = h.Name,
        //                    Times = h.HallTimes
        //                        .Where(ht => c.Cource_Teachers.Any(ct =>
        //                            ct.FacultyMember.FacultyMembersTimes
        //                                .Any(ft => ft.Days == ht.Day && ft.NumberOfHour == ht.Time)))
        //                        .Select(ht => $"{ht.Day} - {ht.Time}")
        //                        .ToList()
        //                })
        //                .ToList()
        //        })
        //        .ToListAsync();

        //    // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
        //    if (courses.Count == 0)
        //    {
        //        Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
        //    }

        //    return View(courses);
        //}

        // عرض القاعات كاملة
        //public async Task<IActionResult> Schedule(int specializationId)
        //{
        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId)) // يظل هذا الشرط للمقررات والدكاترة
        //        .Select(c => new CourseScheduleViewModel
        //        {
        //            CourseName = c.Name,
        //            Teachers = c.Cource_Teachers.Select(ct => new TeacherScheduleViewModel
        //            {
        //                TeacherName = ct.FacultyMember.Name,
        //                Times = ct.FacultyMember.FacultyMembersTimes
        //                    .Select(ft => $"{ft.Days} - {ft.NumberOfHour}")
        //                    .ToList()
        //            }).ToList(),
        //            // لا يوجد شرط لعرض القاعات، سيتم إحضار جميع القاعات
        //            Halls = _context.Halls.Select(h => new HallScheduleViewModel
        //            {
        //                HallName = h.Name,
        //                Times = h.HallTimes.Select(ht => $"{ht.Day} - {ht.Time}")
        //                    .ToList()
        //            }).ToList()
        //        })
        //        .ToListAsync();

        //    // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
        //    if (courses.Count == 0)
        //    {
        //        Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
        //    }

        //    return View(courses);
        //}

        // عرض القاعات حسب المقرر
        //public async Task<IActionResult> Schedule(int specializationId)
        //{
        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId))
        //        .Select(c => new CourseScheduleViewModel
        //        {
        //            CourseName = c.Name,
        //            Teachers = c.Cource_Teachers.Select(ct => new TeacherScheduleViewModel
        //            {
        //                TeacherName = ct.FacultyMember.Name,
        //                Times = ct.FacultyMember.FacultyMembersTimes
        //                    .Select(ft => $"{ft.Days} - {ft.NumberOfHour}")
        //                    .ToList()
        //            }).ToList(),
        //            Halls = c.Table_work_Halls.Select(twh => new HallScheduleViewModel
        //            {
        //                HallName = twh.Hall.Name,
        //                Times = twh.Hall.HallTimes
        //                    .Select(ht => $"{ht.Day} - {ht.Time}")
        //                    .ToList()
        //            }).ToList()
        //        })
        //        .ToListAsync();

        //    // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
        //    if (courses.Count == 0)
        //    {
        //        Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
        //    }

        //    return View(courses);
        //}

        //public async Task<IActionResult> Schedule(int specializationId)
        //{
        //    var courses = await _context.Courses
        //        .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId))
        //        .Select(c => new CourseScheduleViewModel
        //        {
        //            CourseName = c.Name,
        //            Teachers = c.Cource_Teachers.Select(ct => new TeacherScheduleViewModel
        //            {
        //                TeacherName = ct.FacultyMember.Name,
        //                // استخراج الأيام والأوقات من جدول FacultyMembersTimes
        //                Times = ct.FacultyMember.FacultyMembersTimes
        //                    .Select(ft => $"{ft.Days} - {ft.NumberOfHour}")
        //                    .ToList()
        //            }).ToList()
        //        })
        //        .ToListAsync();

        //    // تحقق من البيانات (يمكنك طباعة المعلومات للتأكد)
        //    if (courses.Count == 0)
        //    {
        //        Console.WriteLine("لا توجد بيانات للمقررات في هذا التخصص.");
        //    }

        //    return View(courses);
        //}


        public IActionResult Create()
        {
            
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Name");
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
            return View();
        }
        //public IActionResult ViewTable()
        //{
        //    return View();
        //}

        // POST: Tables/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,WeekDays,Student_count,Level,CourseIds, GroupId,FacultyMemberIds,SpecializationId")] Table table)
        {
            if (ModelState.IsValid)
            {
                _context.Add(table);
                await _context.SaveChangesAsync();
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
            //ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", table.CourseId);
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Name", table.GroupId);
            ViewData["SpecializationId"] = new SelectList(_context.Specializations, "Id", "Name");


            return View(table);
        }
        [HttpGet]
        public async Task<IActionResult> GetLevelsBySpecialization(int specializationId)
        {
            Console.WriteLine("Received Specialization ID for Levels: " + specializationId);

            var levels = await _context.Groups
                .Where(g => g.SpecializationId == specializationId)
                .Select(g => g.Level)
                .Distinct()
                .ToListAsync();

            if (!levels.Any())
            {
                return Json(new { success = false, message = "No levels found for this specialization" });
            }

            return Json(levels);
        }

        [HttpGet]
        public async Task<IActionResult> GetGroupsByLevel(string level)
        {
            // التأكد من أن المستوى مرسل بشكل صحيح
            if (string.IsNullOrEmpty(level))
            {
                return Json(new { success = false, message = "Level is missing." });
            }

            // جلب المجموعات التي تطابق المستوى فقط
            var groups = await _context.Groups
                .Where(g => g.Level == level) // الفلترة بناءً على المستوى كنص
                .Select(g => new { id = g.Id, name = g.Name })
                .ToListAsync();

            // إرجاع النتيجة
            return Json(groups);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentCountByGroup(int groupId)
        {
            // التأكد من أن معرف المجموعة مرسل بشكل صحيح
            if (groupId == 0)
            {
                return Json(0); // إرجاع 0 إذا كانت القيمة فارغة
            }

            // البحث عن عدد الطلاب المرتبط بالمجموعة
            var studentCount = await _context.Groups
                .Where(g => g.Id == groupId)
                .Select(g => g.Number_s) // Number_s هو عمود عدد الطلاب في جدول المجموعات
                .FirstOrDefaultAsync();

            // إرجاع عدد الطلاب
            return Json(studentCount);
        }
        //[HttpGet]
        //public async Task<IActionResult> GetGroupsBySpecialization(int specializationId)
        //{
        //    Console.WriteLine("Received Specialization ID for Groups: " + specializationId);

        //    var groups = await _context.Groups
        //        .Where(g => g.SpecializationId == specializationId)
        //        .Select(g => new { id = g.Id, name = g.Name })
        //        .ToListAsync();

        //    return Json(groups);
        //}

        //[HttpGet]

        //public async Task<IActionResult> GetLevelsByGroup(int groupId)
        //{
        //    // الخطوة 1: البحث عن اسم المجموعة باستخدام Id
        //    var groupName = await _context.Groups
        //        .Where(g => g.Id == groupId)
        //        .Select(g => g.Name)
        //        .FirstOrDefaultAsync();

        //    if (string.IsNullOrEmpty(groupName))
        //    {
        //        return Json(new { success = false, message = "Group not found" });
        //    }

        //    // الخطوة 2: البحث عن جميع الصفوف التي تحتوي على نفس الاسم
        //    var levels = await _context.Groups
        //        .Where(g => g.Name == groupName) // البحث حسب اسم المجموعة
        //        .Select(g => g.Level)
        //        .Distinct() // إزالة التكرارات إذا كانت هناك مستويات مكررة
        //        .ToListAsync();

        //    if (levels == null || !levels.Any())
        //    {
        //        return Json(new { success = false, message = "No levels found for this group" });
        //    }

        //    // الخطوة 3: إرجاع جميع المستويات
        //    return Json(levels);
        //}
        //[HttpGet]
        //public async Task<IActionResult> GetStudentCountByLevel(string level) // مستوى واحد كـ string
        //{
        //    // سجل للتحقق من القيمة المحددة
        //    Console.WriteLine("Received Level: " + level);

        //    if (string.IsNullOrEmpty(level))
        //    {
        //        return Json(0); // إرجاع 0 إذا كانت القيمة فارغة
        //    }

        //    // البحث عن عدد الطلاب المرتبط بالمستوى
        //    var studentCount = await _context.Groups
        //        .Where(g => g.Level == level)
        //        .Select(g => g.Number_s) // Number_s هو عمود عدد الطلاب في جدول المجموعات
        //        .FirstOrDefaultAsync();

        //    // سجل للتحقق من عدد الطلاب
        //    Console.WriteLine("Student Count: " + studentCount);

        //    // إرجاع عدد الطلاب
        //    return Json(studentCount);
        //}
        [HttpGet]
        public async Task<IActionResult> GetCoursesBySpecialization(int specializationId)
        {
            Console.WriteLine("Received Specialization ID: " + specializationId);

            var courses = await _context.Courses
                .Where(c => c.Specializ_courses.Any(sc => sc.SpecializationId == specializationId))
                .Select(c => new { id = c.Id, name = c.Name })
                .ToListAsync();

            return Json(courses);
        }
      
        [HttpGet]
        public async Task<IActionResult> GetFacultyByCourse(int courseId)
        {
            var facultyMembers = await _context.Cource_Teachers
                .Where(ct => ct.CourseId == courseId)
                .Select(ct => new
                {
                    id = ct.FacultyMember.Id,
                    name = ct.FacultyMember.Name
                })
                .ToListAsync();

            return Json(facultyMembers);
        }

      





        // GET: Tables/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table = await _context.Table.FindAsync(id);
            if (table == null)
            {
                return NotFound();
            }
            return View(table);
        }

        // POST: Tables/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Year,WeekDays,Type_table,CourseId, GroupId")] Table table)
        {
            if (id != table.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(table);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TableExists(table.Id))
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
            return View(table);
        }

        // GET: Tables/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var table = await _context.Table
                .FirstOrDefaultAsync(m => m.Id == id);
            if (table == null)
            {
                return NotFound();
            }

            return View(table);
        }

        // POST: Tables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var table = await _context.Table.FindAsync(id);
            if (table != null)
            {
                _context.Table.Remove(table);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TableExists(int id)
        {
            return _context.Table.Any(e => e.Id == id);
        }
    }
}
