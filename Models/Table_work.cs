using System.ComponentModel.DataAnnotations.Schema;
using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
    public class Table_work
    {
        public int Id { get; set; }
        public int? Count_student { get; set; }
        public int? Count_Grop { get; set; }


        // العلاقة الصحيحة: One-to-Many مع Table_work_Hall
        public List<Table_work_Hall>? Table_work_Halls { get; set; }

        // القوائم التي تحدد الاختيارات، لكن يجب أن تكون افتراضية (لتجنب المشاكل)
        public List<int>? SelectedHalls { get; set; } 
        public List<int>? SelectedCources { get; set; } 



    }
}
//[ForeignKey("SpecializationId")]
//public int SpecializationId { get; set; }
//public Specialization? Specialization { get; set; }