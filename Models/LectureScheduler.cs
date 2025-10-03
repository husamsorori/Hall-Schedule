//using System;
//using System.Collections.Generic;
//using System.Linq;
//using hall_schuiling.Models;

//public static class LectureScheduler
//{
//    public class ScheduledLecture
//    {
//        public Course Course { get; set; } // المقرر الدراسي
//        public FacultyMember Professor { get; set; } // الدكتور
//        public Hall Room { get; set; } // القاعة
//        public TimeSlot TimeSlot { get; set; } // فترة الوقت
//    }
//    public class TimeSlot
//    {
//        public int Id { get; set; }
//        public string Day { get; set; }
//        public string StartTime { get; set; }
//        public string EndTime { get; set; }
//    }

//    public class Professor
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public List<TimeSlot> AvailableTimes { get; set; }
//    }

//    public class Room
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public int Capacity { get; set; }
//        public List<TimeSlot> AvailableTimes { get; set; }
//    }

//    public class Course
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public int ProfessorId { get; set; }
//        public int StudentCount { get; set; }
//    }

//    public class ScheduledLecture
//    {
//        public Course Course { get; set; }
//        public Professor Professor { get; set; }
//        public Room Room { get; set; }
//        public TimeSlot TimeSlot { get; set; }
//    }

//    public static List<ScheduledLecture> GenerateSchedule(
//        List<Course> courses,
//        List<Professor> professors,
//        List<Room> rooms)
//    {
//        var schedule = new List<ScheduledLecture>();

//        foreach (var course in courses)
//        {
//            var professor = professors.FirstOrDefault(p => p.Id == course.ProfessorId);
//            if (professor == null) continue;

//            var room = rooms.FirstOrDefault(r => r.Capacity >= course.StudentCount);
//            if (room == null) continue;

//            var availableTime = professor.AvailableTimes
//                .FirstOrDefault(t => room.AvailableTimes.Any(r => r.Day == t.Day && r.StartTime == t.StartTime));

//            if (availableTime != null)
//            {
//                schedule.Add(new ScheduledLecture
//                {
//                    Course = course,
//                    Professor = professor,
//                    Room = room,
//                    TimeSlot = availableTime
//                });
//            }
//        }

//        return schedule;
//    }
//}
