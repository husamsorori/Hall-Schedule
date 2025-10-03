using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
	
	public class Course
	{
		public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال اسم المقرر ")]
        public string Name { get; set; }
		

        [DisplayName("عدد الساعات النطري")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "يجب أن يحتوي عدد الساعات على أرقام فقط")]

        public string? TheoreticalHours { get; set; }
		[DisplayName("عدد الساعات العملي")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "يجب أن يحتوي عدد الساعات على أرقام فقط")]

        public string? PracticalHours { get; set; }
        public List<Cource_Teacher>? Cource_Teachers { get; set; }
        public List<int> SelectedFacultyMember { get; set; }// قائمة ID الدكاتره
        public List<Specializ_course>? Specializ_courses { get; set; }
        public List<int>? SelectedSpecializations { get; set; } // قائمة ID التخصصات

        public List<Table_work_Hall>? Table_work_Halls { get; set; }

        [DisplayName("الكود")]
        [Range(0, int.MaxValue, ErrorMessage = "الكود يجب أن يكون رقمًا صحيحًا موجبًا")]
        public  int Code { get; set; }
        [DisplayName("اللون")]
        //public string? Level { get; set; }
        public string? Color { get; set; } = "#000000";
        public List<Details_Table>? Details_Tables { get; set; }
        //public List<Specialization>? Specialization { get; set; }
    }
}
