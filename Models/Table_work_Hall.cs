using Hall_Schedule.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace hall_schuiling.Models
{
    public class Table_work_Hall
    {
        public int Id { get; set; }
        [ForeignKey("HallId")]
        public int HallId { get; set; }
        public Hall? Hall { get; set; }
        [ForeignKey("Table_workId")]
        public int Table_workId { get; set; }
        public Table_work? Table_work { get; set; }

        [ForeignKey("CourseId")]
        public int CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
