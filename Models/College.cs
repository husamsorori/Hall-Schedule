using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
    public class College
	{
        public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال اسم الكلية ")]
        [RegularExpression(@"^[\p{IsArabic}a-zA-Z\s]*$", ErrorMessage = "اسم الكلية يجب أن يحتوي فقط على أحرف عربية أو إنجليزية ومسافات")]
        public string Name { get; set; }
		
        [ForeignKey("BuildingId")]
        public int BuildingId { get; set; }
		public Building? Building { get; set; }

		public  List<Department>?Departments { get; set; }
    }
}
