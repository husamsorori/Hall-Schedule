using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using Hall_Schedule.Models;
using Microsoft.AspNetCore.Authorization;
using hall_schuiling.Models;

namespace Hall_Schedule.Controllers
{
   
    public class Facility_infoController : Controller
    {
        private readonly ApplicstionDbContext _context;

        public Facility_infoController(ApplicstionDbContext context)
        {
            _context = context;
        }

        // GET: Facility_info
        //public async Task<IActionResult> Index()
        //{
        //    var facilityInfo = await _context.Facility_Infos.FirstOrDefaultAsync(); // أو استخدام ToListAsync إذا كنت ترغب في استرجاع جميع البيانات
        //    ViewData["FacilityInfo"] = facilityInfo; // تمرير البيانات إلى الـ ViewData
        //    return View(await _context.Facility_Infos.ToListAsync());
        //}

        public async Task<IActionResult> Index()
        {
            return View(await _context.Facility_Infos.ToListAsync());
        }
          public async Task<IActionResult> Index1()
        {
            return View();
        }

        // GET: Facility_info/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var facility_info = await _context.Facility_Infos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facility_info == null)
            {
                return NotFound();
            }

            return View(facility_info);
        }

        // GET: Facility_info/Create
        public IActionResult Create()
        {
            return View();
        }
        //if (ModelState.IsValid)
        //{
        //    _context.Add(facility_info);
        //    await _context.SaveChangesAsync();
        //    return Json(new { success = true });
        //}
        // POST: Facility_info/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Name,Addre,Logo")] Facility_info facility_info)
        //{

        //    var file = HttpContext.Request.Form.Files;

        //    if (file.Count > 0 && file[0].Length > 0) // التأكد من أن هناك ملفاً وأنه ليس فارغًا
        //    {
        //        // تحديد المسار داخل wwwroot/imgs
        //        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imgs");
        //        if (!Directory.Exists(uploadsFolder))
        //        {
        //            Directory.CreateDirectory(uploadsFolder); // إنشاء المجلد إذا لم يكن موجودًا
        //        }

        //        // إنشاء اسم فريد للملف باستخدام GUID مع الاحتفاظ بالامتداد الأصلي
        //        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
        //        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        //        // حفظ الملف فعليًا على الخادم
        //        using (var fileStream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file[0].CopyToAsync(fileStream);
        //        }

        //        // حفظ المسار النسبي في قاعدة البيانات
        //        facility_info.Logo = "imgs/" + uniqueFileName;
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(facility_info);
        //        await _context.SaveChangesAsync();
        //        return Json(new { success = true });
        //    }


        //    return View(facility_info);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Facility_info facility_info, IFormFile Logo)
        {
            try
            {
                if (Logo != null && Logo.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imgs");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Logo.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await Logo.CopyToAsync(fileStream);
                    }

                    facility_info.Logo = "imgs/" + uniqueFileName;
                }

                if (ModelState.IsValid)
                {
                    _context.Add(facility_info);
                    await _context.SaveChangesAsync();
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "البيانات غير صحيحة!" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "خطأ في الخادم: " + ex.Message });
            }
        }

        // GET: Facility_info/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var facility_info = await _context.Facility_Infos.FindAsync(id);
            if (facility_info == null)
            {
                return NotFound();
            }
            return View(facility_info);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Addre")] Facility_info facility_info, IFormFile Logo)
        {
            if (id != facility_info.Id)
            {
                return NotFound();
            }

            // إزالة التحقق من صحة حقل `Logo` حتى لا يؤثر على ModelState
            ModelState.Remove("Logo");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingFacility = await _context.Facility_Infos.FindAsync(id);
                    if (existingFacility == null)
                    {
                        return NotFound();
                    }

                    // الاحتفاظ بالصورة القديمة إذا لم يتم رفع صورة جديدة
                    if (Logo == null || Logo.Length == 0)
                    {
                        facility_info.Logo = existingFacility.Logo;
                    }
                    else
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imgs");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Logo.FileName);
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await Logo.CopyToAsync(fileStream);
                        }

                        facility_info.Logo = "imgs/" + uniqueFileName;
                    }

                    // تحديث البيانات
                    existingFacility.Name = facility_info.Name;
                    existingFacility.Addre = facility_info.Addre;
                    existingFacility.Logo = facility_info.Logo;

                    _context.Update(existingFacility);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Facility_infoExists(facility_info.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return Json(new { success = false, message = "البيانات غير صحيحة!" });
        }

        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var facility_info = await _context.Facility_Infos.FindAsync(id);
        //    if (facility_info == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(facility_info);
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Addre,Logo")] Facility_info facility_info)
        //{
        //    if (id != facility_info.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(facility_info);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!Facility_infoExists(facility_info.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return Json(new { success = true });
        //    }
        //    return View(facility_info);
        //}

        // GET: Facility_info/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var facility_info = await _context.Facility_Infos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facility_info == null)
            {
                return NotFound();
            }

            return View(facility_info);
        }

        // POST: Facility_info/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var facility_info = await _context.Facility_Infos.FindAsync(id);
            if (facility_info != null)
            {
                _context.Facility_Infos.Remove(facility_info);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Facility_infoExists(int id)
        {
            return _context.Facility_Infos.Any(e => e.Id == id);
        }
    }
}
