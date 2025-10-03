using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
	public class FacultyMember
	{
        public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال الاسم ")]
        [RegularExpression(@"^[\p{IsArabic}a-zA-Z\s]*$", ErrorMessage = "الاسم  يجب أن يحتوي فقط على أحرف عربية أو إنجليزية ومسافات")]
        public string? Name { get; set; }
		[DisplayName("التخصص")]
		public string? Specialization { get; set; }
        [DisplayName("رقم الهاتف")]
        [Required(ErrorMessage = "يجب ادخال رقم الجوال")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "يجب أن يحتوي رقم الجوال على أرقام فقط")]
        //[RegularExpression(@"^\+?[0-9]{10,14}$", ErrorMessage = "رقم الواتساب يجب أن يحتوي على أرقام ورمز البلد فقط ويجب أن يكون بين 10 و14 رقمًا")]
        public string Phone { get; set; }
        [DisplayName("الدرجة العلمبة")]
		public string? AcademicDegree { get; set; }

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        [DisplayName("الإيميل")]
		public string? Email { get; set; }
		[DisplayName("الخبرة")]
		public string? Experience { get; set; }
		[DisplayName("رقم الواتس")]
        //[RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "رقم الواتساب يجب أن يحتوي على أرقام ورمز البلد فقط")]
        [Required(ErrorMessage = "يجب ادخال رقم الواتس")]
        //[RegularExpression(@"^\+?[0-9]{6,14}$", ErrorMessage = "رقم الواتساب يجب أن يحتوي على أرقام ورمز البلد فقط ويجب أن يكون بين 6 و14 رقمًا")]
        public int? WhatsAppNumber { get; set; }


		[DisplayName("السيرة الذاتية")]
		public string? Cv { get; set; }

        public List<FacultyMembersTime>? FacultyMembersTimes { get; set; }
        public List<Cource_Teacher>? Cource_Teachers { get; set; }
        public List<int>? SelectedCource { get; set; }
        //public List<LectureScheduleDetails>? LectureScheduleDetailss { get; set; }
    }
}
