using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace hall_schuiling.Models
{
    public class Building
    {
        public int Id { get; set; }
        [DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال الاسم ")]
        public string? Name { get; set; }
        [DisplayName("عدد الادوار")]
        [Required(ErrorMessage = "  يجب ادخال عدد الادوار ")]
        [Range(1, int.MaxValue, ErrorMessage = "عدد الادوار يجب أن يكون رقمًا صحيحًا موجبًا")]

        public int? NumberOfFloors { get; set; }
        [DisplayName("عدد القاعات")]
        [Required(ErrorMessage = "  يجب ادخال عدد القاعات ")]
        [Range(1, int.MaxValue, ErrorMessage = "عدد القاعات يجب أن يكون رقمًا صحيحًا موجبًا")]

        public int? NumberOfHalls { get; set; }
        [DisplayName("العنوان")]
        public string? Address { get; set; }

        public List<Hall>? Halls { get; set; }
        public List<College>? College { get; set; }
    }
}
