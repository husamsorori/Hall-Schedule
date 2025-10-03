using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace hall_schuiling.Models
{
    public class Specializ_course// مقرر التخصص
    {

        public int Id { get; set; }
        [DisplayName("المقرر")]

        [ForeignKey("CourseId")]
        public int CourseId { get; set; }//المقرر
        public Course? Course { get; set; }

 

        [DisplayName("التخصص")]

        [ForeignKey("SpecializationId")]
        public int SpecializationId { get; set; }//التخصص
        public Specialization? Specializations { get; set; }
    }
}
