using System.ComponentModel.DataAnnotations.Schema;
using hall_schuiling.Models;

namespace Hall_Schedule.Models
{
    public class Details_Table
    {
        public int Id { get; set; }

        [ForeignKey("GroupId")]
        public int GroupId { get; set; }// المجموعات
        public Group? GetGroup { get; set; }
        [ForeignKey("CourseId")]
        public int CourseId { get; set; }//المقرر
        public Course? Course { get; set; }
        //public string? Del_Day { get; set; }//حذف ايام المقرر
        [ForeignKey("FacultyMembersTimeId")]
        public int FacultyMembersTimeId { get; set; }// وقت عضو هيئه التدريس
        public FacultyMembersTime? GetFacultyMembersTime { get; set; }

        [ForeignKey("HallId")]
        public int HallId { get; set; }// القاعات
        public Hall? GetHall { get; set; }

        [ForeignKey("Cource_TeacherId")]
        public int Cource_TeacherId { get; set; }//مدرس المقرر
        public Cource_Teacher? GetCource_Teacher { get; set; }
    }
}
