using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hall_schuiling.Models
{
	public class Student
	{
		public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال الاسم ")]
        [RegularExpression(@"^[\p{IsArabic}a-zA-Z\s]*$", ErrorMessage = "الاسم  يجب أن يحتوي فقط على أحرف عربية أو إنجليزية ومسافات")]
        public string Name { get; set; }
        [Required(ErrorMessage = "  يجب ادخال البريد الإلكتروني ")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        public string Email { get; set; }
		[DisplayName("الرقم الأكاديمي")]
        [Required(ErrorMessage = "  يجب ادخال الرقم الأكاديمي ")]
        [Range(1, int.MaxValue, ErrorMessage = "الرقم الأكاديمي يجب أن يكون رقمًا صحيحًا موجبًا")]
        public int AcademicNumber { get; set; }
        [Required(ErrorMessage = "  يجب ادخال رقم الواتساب ")]
        [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "رقم الواتساب يجب أن يحتوي على أرقام ورمز البلد فقط")]
        public string WhatsappNumber { get; set; }
        public string? Level { get; set; }
        public string? Spesio { get; set; }
        [DisplayName("الرقم الحساب")]
        [Range(1, int.MaxValue, ErrorMessage = "رقم الحساب يجب أن يكون رقمًا صحيحًا موجبًا")]
        public string? Account { get; set; }

        [ForeignKey("GroupId")]
        public int GroupId { get; set; }
        public Group? Group { get; set; }

        //[ForeignKey("SpecializationId")]
        //public int SpecializationId { get; set; }
        //public Specialization? Specialization { get; set; }
        //[ForeignKey("GroupId")]

    }
}
