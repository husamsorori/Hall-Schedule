using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace hall_schuiling.Models
{
    public class Facility_info
    {
        public int Id { get; set; }
        [DisplayName("اسم المنشاة")]
        [Required(ErrorMessage = "  يجب ادخال اسم المنشاة ")]
        [RegularExpression(@"^[\p{IsArabic}a-zA-Z\s]*$", ErrorMessage = "اسم المنشاة يجب أن يحتوي فقط على أحرف عربية أو إنجليزية ومسافات")]
        public string Name { get; set; }
        [DisplayName("عنوان المنشاة")]
        public string? Addre { get; set; }
        public string? Logo { get; set; }

    }
}
