using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
    public class Hall
	{

		public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال اسم القاعة ")]
        public string? Name { get; set; }
		[DisplayName("السعة")]
        [Required(ErrorMessage = "  يجب ادخال سعة القاعة ")]
        [Range(1, int.MaxValue, ErrorMessage = "سعة القاعة يجب أن يكون رقمًا صحيحًا موجبًا")]
        public int capacity { get; set; }

		public string? Type { get; set; }
		[DisplayName("عنوان")]
		public string? Address { get; set; }


        [ForeignKey("BuildingId")]
        public int BuildingId { get; set; }
        public Building? Building { get; set; }

        public List<Table_work_Hall>? Table_work_Halls { get; set; }

        public List<Details_Table>? Details_Tables { get; set; }
        public List<HallTime>? HallTimes { get; set; }
    }
}
