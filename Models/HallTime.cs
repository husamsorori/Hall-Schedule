using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hall_schuiling.Models
{
	public class HallTime
	{
		public int Id { get; set; }
		[DisplayName("الوقت ")]
        [Required(ErrorMessage = "  يجب ادخال وقت القاعة  ")]
        public string Time { get; set; }
        [DisplayName("اليوم ")]
        [Required(ErrorMessage = "  يجب ادخال اليوم القاعة  ")]
        public string Day { get; set; }

        [ForeignKey("HallId")]
        public int HallId { get; set; }
        public Hall? Hall { get; set; }
        //public Hall? Hall { get; set; }
        ////[ForeignKey("HallId")]
        //public int HallId { get; set; }
    }
}
