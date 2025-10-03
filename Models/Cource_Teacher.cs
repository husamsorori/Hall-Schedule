using hall_schuiling.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hall_Schedule.Models
{
    public class Cource_Teacher
    {

        public int Id { get; set; }
        [DisplayName("المقرر")]

        [ForeignKey("CourseId")]
        public int CourseId { get; set; }//المقرر
        public Course? Course { get; set; }
        [DisplayName("الدكتور")]

        [ForeignKey("FacultyMemberId")]
        public int? FacultyMemberId { get; set; }// عضو هيئه التدريس
        public FacultyMember? FacultyMember { get; set; }
        [DisplayName("المجموعه")]

        [ForeignKey("GroupId")]
        public int? GroupId { get; set; }// المجموعه
        public Group? GetGroup { get; set; }
        [DisplayName("الوقت")]

        [ForeignKey("FacultyMembersTimeId")]
        public int? FacultyMembersTimeId { get; set; }// وقت عضو هيئه التدريس
        public FacultyMembersTime? GetFacultyMembersTime { get; set; }

        public List<Details_Table>? Details_Tables { get; set; }

    }
}
