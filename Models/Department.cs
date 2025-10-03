using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hall_schuiling.Models
{
	public class Department
	{
		public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال اسم القسم ")]
        [RegularExpression(@"^[\p{IsArabic}a-zA-Z\s]*$", ErrorMessage = "اسم القسم يجب أن يكون أحرف عربية أو إنجليزية ")]
        public string Name { get; set; }


        [ForeignKey("CollegeId")]
        public int CollegeId { get; set; }
     
        public College? College { get; set; }
        

        //public List<Specialization>? Specializations { get; set; }
    }
}
