using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
	public class FacultyMembersTime
    {
        public int Id { get; set; }
		[DisplayName("عدد الساعات")]
        [Required(ErrorMessage = "  يجب ادخال  عدد الساعات  ")]
        public string NumberOfHour { get; set; }
		[DisplayName("الأيام")]
		public string? Days { get; set; }


        [ForeignKey("FacultyMemberId")]
        public int FacultyMemberId { get; set; }
        public FacultyMember? FacultyMember { get; set; }
        public List<Cource_Teacher>? Cource_Teachers { get; set; }
        public List<Details_Table>? Details_Tables { get; set; }
        //public FacultyMember? FacultyMember { get; set; }
        ////[ForeignKey("FacultyMemberId")]
        //public int FacultyMemberId { get; set; }
    }
}
