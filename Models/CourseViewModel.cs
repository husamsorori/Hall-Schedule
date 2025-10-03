using hall_schuiling.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hall_Schedule.Models
{
    public class CourseViewModel
    {
        public Course Course { get; set; }
        public List<int> SelectedSpecializations { get; set; }  // التخصصات المختارة
        public IEnumerable<SelectListItem> Specializations { get; set; }  // التخصصات المتاحة
    }

}
