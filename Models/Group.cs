using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;
using System.Security.Principal;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
	public class Group
	{
        public int Id { get; set; }
		[DisplayName("الاسم")]
        [Required(ErrorMessage = "  يجب ادخال اسم المجموعة ")]
        public string Name { get; set; }

        public string Level { get; set; }
        [DisplayName("عدد الطلاب ")]
        [Required(ErrorMessage = "  يجب ادخال عدد الطلاب  ")]
        public int Number_s { get; set; }

        //[DisplayName("رقم المجموعة")]
        //      [Required(ErrorMessage = "  يجب ادخال رقم المجموعة ")]
        //      public int Number { get; set; }

        [DisplayName(" عدد الطلاب عملي")]
        //[Required(ErrorMessage = "  يجب ادخال عدد الطلاب عملي ")]
        //public int? Number_s_d { get; set; }
        [ForeignKey("SpecializationId")]
        public int SpecializationId { get; set; }
        public Specialization? Specialization { get; set; }

       
        //[ForeignKey("LevelId")]
        
        //public Level? Level { get; set; }

        //public List<Reservation>? Reservations { get; set; }
        public List<Student>? Students { get; set; }

        public List<Cource_Teacher>? Cource_Teachers { get; set; }
        public List<Details_Table>? Details_Tables { get; set; }
    }
}
