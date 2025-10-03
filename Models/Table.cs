using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using Microsoft.VisualBasic;
using hall_schuiling.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hall_Schedule.Models
{
	public class Table
	{
		public int Id { get; set; }
        [DisplayName("اسم الجدول")]
        [Required(ErrorMessage = "  يجب ادخال اسم الجدول ")]
        public required string Name { get; set; }
       
        [DisplayName("الايام")]
        public  string? WeekDays { get; set; }
        //[DisplayName("الايام")]
        //public string? WeekDays { get; set; }
        [DisplayName(" المستوى")]
        public string? Level { get; set; }
        [DisplayName("المجموعه")]

        [ForeignKey("GroupId")]
        public int? GroupId { get; set; }// المجموعات
        public int? Student_count { get; set; }// المجموعات
        public Group? GetGroup { get; set; }
     
        [DisplayName("المقرر")]
        public List<int> CourseIds { get; set; } // دعم اختيار مقررات متعددة
        [DisplayName("الدكتور")]
        public List<int> FacultyMemberIds { get; set; } // دعم اختيار مقررات متعددة

        [DisplayName("التخصص")]
        [ForeignKey("SpecializationId")]
        public int SpecializationId { get; set; }//التخصص
        public Specialization? Specializations { get; set; }

    }
}
