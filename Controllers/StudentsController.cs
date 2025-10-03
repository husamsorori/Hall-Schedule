using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using hall_schuiling.Models;
using OfficeOpenXml;
using ClosedXML.Excel;

using System.IO;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace Hall_Schedule.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public StudentsController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var applicstionDbContext = _context.Students.Include(s => s.Group);
            var groups = await _context.Groups.ToListAsync();

            // تمرير قائمة الطلاب إلى الواجهة
          

            // تمرير قائمة المجموعات إلى الواجهة
            ViewBag.Groups = groups;
            return View(await applicstionDbContext.ToListAsync());
        }

        // GET: Students/Details/5
        [HttpPost]
        public async Task<IActionResult> ImportFromExcel(IFormFile file, int groupId)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    TempData["ImportMessage"] = "لم يتم تحديد ملف للاستيراد.";
                    return RedirectToAction("Index");
                }

                var students = new List<Student>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rowCount = worksheet.RowsUsed().Count();

                        for (int row = 2; row <= rowCount; row++) // يبدأ من الصف الثاني لتجاهل العناوين
                        {
                            try
                            {
                                var name = worksheet.Cell(row, 1).Value.ToString();
                                var email = worksheet.Cell(row, 2).Value.ToString();
                                var academicNumberStr = worksheet.Cell(row, 3).Value.ToString();
                                var whatsappNumber = worksheet.Cell(row, 4).Value.ToString();
                                var level = worksheet.Cell(row, 5).Value.ToString();
                                var spesio = worksheet.Cell(row, 6).Value.ToString();
                                var accountStr = worksheet.Cell(row, 7).Value.ToString();

                                // التحقق من صحة البيانات
                                if (string.IsNullOrEmpty(name) || !Regex.IsMatch(name, @"^[\p{IsArabic}a-zA-Z\s]*$"))
                                {
                                    throw new Exception($"الاسم غير صالح في الصف {row}");
                                }

                                if (string.IsNullOrEmpty(email) || !new EmailAddressAttribute().IsValid(email))
                                {
                                    throw new Exception($"البريد الإلكتروني غير صالح في الصف {row}");
                                }

                                if (!int.TryParse(academicNumberStr, out int academicNumber) || academicNumber <= 0)
                                {
                                    throw new Exception($"الرقم الأكاديمي غير صالح في الصف {row}");
                                }

                                if (string.IsNullOrEmpty(whatsappNumber) || !Regex.IsMatch(whatsappNumber, @"^\+?[0-9]+$"))
                                {
                                    throw new Exception($"رقم الواتساب غير صالح في الصف {row}");
                                }

                                if (!string.IsNullOrEmpty(accountStr) && (!int.TryParse(accountStr, out int account) || account <= 0))
                                {
                                    throw new Exception($"رقم الحساب غير صالح في الصف {row}");
                                }

                                // إضافة الطالب إلى القائمة
                                students.Add(new Student
                                {
                                    Name = name,
                                    Email = email,
                                    AcademicNumber = academicNumber,
                                    WhatsappNumber = whatsappNumber,
                                    Level = level,
                                    Spesio = spesio,
                                    Account = accountStr,
                                    GroupId = groupId
                                });
                            }
                            catch (Exception ex)
                            {
                                // تسجيل الخطأ للصف الحالي
                                TempData["ImportMessage"] += $"<br>خطأ في الصف {row}: {ex.Message}";
                            }
                        }
                    }
                }

                if (students.Any())
                {
                    _context.Students.AddRange(students);
                    await _context.SaveChangesAsync();

                    TempData["ImportMessage"] += $"تم استيراد {students.Count} طالب بنجاح!";
                }
                else
                {
                    TempData["ImportMessage"] += "<br>لم يتم استيراد أي بيانات من الملف.";
                }
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ العام
                TempData["ImportMessage"] = $"حدث خطأ أثناء الاستيراد: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
        //public async Task<IActionResult> ImportFromExcel(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //    {
        //        TempData["ImportMessage"] = "لم يتم تحديد ملف للاستيراد.";
        //        return RedirectToAction("Index");
        //    }

        //    var students = new List<Student>();

        //    using (var stream = new MemoryStream())
        //    {
        //        await file.CopyToAsync(stream);

        //        using (var workbook = new XLWorkbook(stream))
        //        {
        //            var worksheet = workbook.Worksheet(1);
        //            var rowCount = worksheet.RowsUsed().Count();

        //            for (int row = 2; row <= rowCount; row++) // يبدأ من الصف الثاني لتجاهل العناوين
        //            {
        //                students.Add(new Student
        //                {
        //                    Name = worksheet.Cell(row, 1).Value.ToString(),
        //                    Email = worksheet.Cell(row, 2).Value.ToString(),
        //                    AcademicNumber = int.Parse(worksheet.Cell(row, 3).Value.ToString()),
        //                    WhatsappNumber = worksheet.Cell(row, 4).Value.ToString(),
        //                    Level = worksheet.Cell(row, 5).Value.ToString(),
        //                    Spesio = worksheet.Cell(row, 6).Value.ToString(),
        //                    Account = worksheet.Cell(row, 7).Value.ToString(),
        //                    GroupId = int.Parse(worksheet.Cell(row, 8).Value.ToString())
        //                });
        //            }
        //        }
        //    }

        //    if (students.Any())
        //    {
        //        _context.Students.AddRange(students);
        //        await _context.SaveChangesAsync();

        //        TempData["ImportMessage"] = $"تم استيراد {students.Count} طالب بنجاح!";
        //    }
        //    else
        //    {
        //        TempData["ImportMessage"] = "لم يتم استيراد أي بيانات من الملف.";
        //    }

        //    return RedirectToAction("Index");
        //}


        //[HttpPost]
        //    public async Task<IActionResult> ImportFromExcel(IFormFile file)
        //    {
        //        if (file == null || file.Length == 0)
        //        {
        //            return RedirectToAction("Index");
        //        }

        //        var students = new List<Student>();

        //        using (var stream = new MemoryStream())
        //        {
        //            await file.CopyToAsync(stream);

        //            using (var workbook = new XLWorkbook(stream))
        //            {
        //                var worksheet = workbook.Worksheet(1);
        //                var rowCount = worksheet.RowsUsed().Count();

        //                for (int row = 2; row <= rowCount; row++) // يبدأ من الصف الثاني لتجاهل العناوين
        //                {
        //                    students.Add(new Student
        //                    {
        //                        Name = worksheet.Cell(row, 1).Value.ToString(),
        //                        Email = worksheet.Cell(row, 2).Value.ToString(),
        //                        AcademicNumber = int.Parse(worksheet.Cell(row, 3).Value.ToString()),
        //                        WhatsappNumber = worksheet.Cell(row, 4).Value.ToString(),
        //                        Level = worksheet.Cell(row, 5).Value.ToString(),
        //                        Spesio = worksheet.Cell(row, 6).Value.ToString(),
        //                        Account = worksheet.Cell(row, 7).Value.ToString(),
        //                        GroupId = int.Parse(worksheet.Cell(row, 8).Value.ToString())
        //                    });
        //                }
        //            }
        //        }

        //        // هنا يمكنك إضافة الطلاب إلى قاعدة البيانات
        //         _context.Students.AddRange(students);
        //         await _context.SaveChangesAsync();

        //        return RedirectToAction("Index");
        //    }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var student = await _context.Students
                .Include(s => s.Group)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id");
            return View();
        }

        // POST: Students/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,AcademicNumber,WhatsappNumber,Spesio,Level,Account,GroupId")] Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Name", student.GroupId);
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
				return RedirectToAction(nameof(Index));
			}
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Name", student.GroupId);
            return View(student);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,AcademicNumber,WhatsappNumber,Spesio,LevelAccount,GroupId")] Student student)
        {
            if (id != student.Id)
            {
				return RedirectToAction(nameof(Index));
			}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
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
            ViewData["GroupId"] = new SelectList(_context.Groups, "Id", "Id", student.GroupId);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
				return RedirectToAction(nameof(Index));
			}

            var student = await _context.Students
                .Include(s => s.Group)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
				return RedirectToAction(nameof(Index));
			}

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
