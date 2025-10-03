using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
	public class Specialization
	{

		public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال الاسم التخصص")]
        [RegularExpression(@"^[\p{IsArabic}a-zA-Z\s]*$", ErrorMessage = "الاسم  يجب أن يحتوي فقط على أحرف عربية أو إنجليزية ومسافات")]
        public string Name { get; set; }
		[DisplayName("أيام التدريس")]
		public string? TeachingDays { get; set; }
		[DisplayName("المقرر")]
		//public string? Courses { get; set; }

        [ForeignKey("DepartmentId")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        //[ForeignKey("CourseId")]
        //public int CourseId { get; set; }
        //public Course? Course { get; set; }

        //public Department? Department { get; set; }
        ////[ForeignKey("DepartmentId")]
        //public int DepartmentId { get; set; }


        //public List<Level>? Levels { get; set; }
        public List<Specializ_course>? Specializ_courses { get; set; }
        public List<Table_work>? Table_work { get; set; }
        public List<Group>? Group { get; set; }
        public List<Table>? Table { get; set; }

    }
}
