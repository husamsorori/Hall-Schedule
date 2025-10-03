using Hall_Schedule.Data;
using Microsoft.AspNetCore.Mvc;
public class FacilityInfoViewComponent : ViewComponent
{
    private readonly ApplicstionDbContext _context;

    public FacilityInfoViewComponent(ApplicstionDbContext context)
    {
        _context = context;
    }

    // Invoke هو الميثود الذي سيتم استدعاؤه لعرض الـ ViewComponent
    public IViewComponentResult Invoke()
    {
        // يمكنك جلب البيانات من قاعدة البيانات
        var facilityInfo = _context.Facility_Infos.FirstOrDefault();  // هنا جلبت أول عنصر كمثال
        return View(facilityInfo);  // إرسال البيانات إلى الـ View
    }
}
