using hall_schuiling.Models;

namespace Hall_Schedule.Models
{
    public class ScheduleChromosome
    {
        public List<CourseAssignment> Assignments { get; set; } = new List<CourseAssignment>();
        public double Fitness { get; set; }
    }

    public class CourseAssignment
    {
        public int CourseId { get; set; }
        public int HallId { get; set; }
        public string Day { get; set; }
        public string Time { get; set; }
        public int ProfessorId { get; set; }
    }

    public class ScheduledLecture
    {
        public Course Course { get; set; }
        public FacultyMember Professor { get; set; }
        public Hall Room { get; set; }
        public HallTime TimeSlot { get; set; }
    }

    public class CourseScheduleViewModel
    {
        public string CourseName { get; set; }
        public List<TeacherScheduleViewModel> Teachers { get; set; }
        public List<HallScheduleViewModel> Halls { get; set; }
        public string CourseHours { get; set; }
    }

    public class TeacherScheduleViewModel
    {
        public string TeacherName { get; set; }
        public List<string> Times { get; set; }
    }

    public class HallScheduleViewModel
    {
        public string HallName { get; set; }
        public List<string> Times { get; set; }
    }
}
