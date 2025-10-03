using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using hall_schuiling.Models;
using Hall_Schedule.Models;

namespace Hall_Schedule.Services
{
    public class GeneticAlgorithmService
    {

//populationSize: حجم السكان (عدد الجداول الزمنية الأولية).

//eliteSize: عدد أفضل الجداول الزمنية التي يتم الاحتفاظ بها في كل جيل.

//mutationRate: معدل الطفرة(احتمالية إجراء تغييرات عشوائية على الجداول الزمنية).

//generations: عدد الأجيال(عدد المرات التي يتم فيها تحسين الجداول الزمنية).
        public List<ScheduledLecture> GenerateSchedule(List<Course> courses, List<Hall> halls, List<FacultyMember> facultyMembers, List<Cource_Teacher> courseTeachers, List<string> days, int studentCount, int populationSize = 100, int eliteSize = 20, double mutationRate = 0.01, int generations = 100)
        {
            // تهيئة السكان الأولي
            var population = new List<ScheduleChromosome>();
            for (int i = 0; i < populationSize; i++)
            {
                var chromosome = new ScheduleChromosome();
                foreach (var course in courses)
                {
                    foreach (var day in days)
                    {
                        var courseTeacher = courseTeachers.FirstOrDefault(ct => ct.CourseId == course.Id);
                        if (courseTeacher != null)
                        {
                            var professor = facultyMembers.FirstOrDefault(f => f.Id == courseTeacher.FacultyMemberId);
                            if (professor != null)
                            {
                                var professorTimes = professor.FacultyMembersTimes
                                    .Where(t => t.Days == day)
                                    .ToList();

                                foreach (var professorTime in professorTimes)
                                {
                                    var hall = halls.FirstOrDefault(h => h.capacity >= studentCount);
                                    if (hall != null)
                                    {
                                        string timeSlot = GetTimeSlotBasedOnCourseHours(course.TheoreticalHours, professorTime.NumberOfHour);

                                        if (!chromosome.Assignments.Any(a => a.Day == day && a.Time == timeSlot))
                                        {
                                            chromosome.Assignments.Add(new CourseAssignment
                                            {
                                                CourseId = course.Id,
                                                HallId = hall.Id,
                                                Day = day,
                                                Time = timeSlot,
                                                ProfessorId = professor.Id
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                population.Add(chromosome);
            }

            // التطور عبر الأجيال
            for (int generation = 0; generation < generations; generation++)
            {
                foreach (var chromosome in population)
                {
                    chromosome.Fitness = CalculateFitness(chromosome, courses, halls, facultyMembers, studentCount);
                }

                var elite = SelectBest(population, eliteSize);
                var newPopulation = new List<ScheduleChromosome>();

                while (newPopulation.Count < populationSize)
                {
                    var parent1 = elite[new Random().Next(elite.Count)];
                    //يتم اختيار جدول زمني عشوائي (parent1) من أفضل الجداول (elite).
                    var parent2 = elite[new Random().Next(elite.Count)];
                    var child = Crossover(parent1, parent2);
                    //يتم إنشاء جدول زمني جديد (child) عن طريق دمج (Crossover) الجدولين الزمنيين (parent1 و parent2).


                    Mutate(child, mutationRate, halls, days);// تغيرات عشوائيه على الجدول الجديد
                    newPopulation.Add(child);
                }

                population = newPopulation;
            }

            // اختيار أفضل جدول زمني
            var bestSchedule = population.OrderByDescending(c => c.Fitness).FirstOrDefault();

            // تحويل النتائج إلى ScheduledLecture
            var schedule = bestSchedule?.Assignments
                .Select(a => new ScheduledLecture
                {
                    Course = courses.FirstOrDefault(c => c.Id == a.CourseId),
                    Professor = facultyMembers.FirstOrDefault(f => f.Id == a.ProfessorId),
                    Room = halls.FirstOrDefault(h => h.Id == a.HallId),
                    TimeSlot = new HallTime
                    {
                        Day = a.Day,
                        Time = a.Time
                    }
                })
                .ToList();

            return schedule ?? new List<ScheduledLecture>();
        }

        private string GetTimeSlotBasedOnCourseHours(string courseHours, string professorTime)
        {
            if (string.IsNullOrEmpty(professorTime) || !professorTime.Contains(" - "))
            {
                return "8:00 - 10:00";// ارجاع وقت الدكتور غير فارغ بدلا من الافتراضي
            }

            if (courseHours == "3")
            {
                return professorTime;
            }
            else
            {
                var timeParts = professorTime.Split(" - ");
                if (timeParts.Length >= 2)
                {
                    return timeParts[0] + " - " + timeParts[1].Split(":")[0] + ":00";
                }
                else
                {
                    return "8:00 - 10:00";
                }
            }
        }

        private double CalculateFitness(ScheduleChromosome chromosome, List<Course> courses, List<Hall> halls, List<FacultyMember> facultyMembers, int studentCount)
        {
            double fitness = 0;

            foreach (var assignment in chromosome.Assignments)
            {
                var course = courses.FirstOrDefault(c => c.Id == assignment.CourseId);
                var professor = facultyMembers.FirstOrDefault(f => f.Id == assignment.ProfessorId);
                var hall = halls.FirstOrDefault(h => h.Id == assignment.HallId);

                if (course != null && professor != null && hall != null)
                {
                    var professorTime = professor.FacultyMembersTimes
                        .FirstOrDefault(t => t.Days == assignment.Day && t.NumberOfHour == assignment.Time);
                    //يتم البحث عن الوقت الذي يتطابق مع اليوم(assignment.Day) والوقت(assignment.Time) المحددين للمدرس(professor).

                    if (professorTime != null)
                    {
                        fitness += 1;
                    }

                    if (hall.capacity < studentCount)
                    {
                        fitness -= 10;
                    }

                    if (course.TheoreticalHours == "3" && assignment.Time != "3")
                    {
                        fitness -= 10;
                    }
                }
            }

            return fitness;
        }

        private List<ScheduleChromosome> SelectBest(List<ScheduleChromosome> population, int eliteSize)
        {
            return population
                .OrderByDescending(c => c.Fitness)//يتم إرجاع قائمة أفضل الجداول الزمنية (elite) بناءً على اللياقة.
                .Take(eliteSize)
                .ToList();
        }

        private ScheduleChromosome Crossover(ScheduleChromosome parent1, ScheduleChromosome parent2)
        {
            var child = new ScheduleChromosome();
            int crossoverPoint = new Random().Next(parent1.Assignments.Count);//يتم اختيار رقم عشوائي بين 0 وعدد المحاضرات المجدولة في الجدول الزمني.



            for (int i = 0; i < parent1.Assignments.Count; i++)
            {
                if (i < crossoverPoint)
                {
                    child.Assignments.Add(parent1.Assignments[i]);
                }
                else
                {
                    child.Assignments.Add(parent2.Assignments[i]);
                }
            }

            return child;
        }

        private void Mutate(ScheduleChromosome chromosome, double mutationRate, List<Hall> halls, List<string> days)
        {
            var random = new Random();//يتم إنشاء كائن Random لتوليد أرقام عشوائية.

            foreach (var assignment in chromosome.Assignments)
            {
                if (random.NextDouble() < mutationRate)//إذا كان الرقم العشوائي أقل من mutationRate، يتم تنفيذ الكود داخل if (أي إجراء الطفرة).


                {
                    // تصفية القاعات التي تحتوي على أوقات متاحة
                    var availableHalls = halls.Where(h => h.HallTimes != null && h.HallTimes.Count > 0).ToList();

                    if (availableHalls.Count == 0)
                    {
                        continue; // تخطي إذا لم تكن هناك قاعات متاحة
                    }

                    var hall = availableHalls[random.Next(availableHalls.Count)];
                    var day = days[random.Next(days.Count)];

                    var hallTime = hall.HallTimes[random.Next(hall.HallTimes.Count)];
                    assignment.HallId = hall.Id;
                    assignment.Day = day;
                    assignment.Time = hallTime.Time;
                }
            }
        }
    }    //public class GeneticAlgorithmService
    //{
    //    public List<ScheduledLecture> GenerateSchedule(List<Course> courses, List<Hall> halls, List<FacultyMember> facultyMembers, List<string> days, int studentCount, int populationSize = 100, int eliteSize = 20, double mutationRate = 0.01, int generations = 100)
    //    {
    //        // تهيئة السكان الأولي
    //        var population = new List<ScheduleChromosome>();
    //        for (int i = 0; i < populationSize; i++)
    //        {
    //            var chromosome = new ScheduleChromosome();
    //            foreach (var course in courses)
    //            {
    //                foreach (var day in days)
    //                {
    //                    var hall = halls[new Random().Next(halls.Count)];
    //                    var hallTime = hall.HallTimes[new Random().Next(hall.HallTimes.Count)];

    //                    // اختيار الدكتور بشكل عشوائي
    //                    var professor = facultyMembers[new Random().Next(facultyMembers.Count)];

    //                    chromosome.Assignments.Add(new CourseAssignment
    //                    {
    //                        CourseId = course.Id,
    //                        HallId = hall.Id,
    //                        Day = day,
    //                        Time = hallTime.Time,
    //                        ProfessorId = professor.Id
    //                    });
    //                }
    //            }
    //            population.Add(chromosome);
    //        }

    //        // التطور عبر الأجيال
    //        for (int generation = 0; generation < generations; generation++)
    //        {
    //            // حساب اللياقة لكل فرد
    //            foreach (var chromosome in population)
    //            {
    //                chromosome.Fitness = CalculateFitness(chromosome, courses, halls, facultyMembers, studentCount);
    //            }

    //            // اختيار أفضل الأفراد
    //            var elite = SelectBest(population, eliteSize);

    //            // توليد الجيل الجديد
    //            var newPopulation = new List<ScheduleChromosome>();
    //            while (newPopulation.Count < populationSize)
    //            {
    //                var parent1 = elite[new Random().Next(elite.Count)];
    //                var parent2 = elite[new Random().Next(elite.Count)];
    //                var child = Crossover(parent1, parent2);
    //                Mutate(child, mutationRate, halls, days);
    //                newPopulation.Add(child);
    //            }

    //            population = newPopulation;
    //        }

    //        // اختيار أفضل جدول زمني
    //        var bestSchedule = population.OrderByDescending(c => c.Fitness).FirstOrDefault();

    //        // تحويل النتائج إلى ScheduledLecture
    //        var schedule = bestSchedule?.Assignments
    //            .Select(a => new ScheduledLecture
    //            {
    //                Course = courses.FirstOrDefault(c => c.Id == a.CourseId),
    //                Professor = facultyMembers.FirstOrDefault(f => f.Id == a.ProfessorId),
    //                Room = halls.FirstOrDefault(h => h.Id == a.HallId),
    //                TimeSlot = new HallTime
    //                {
    //                    Day = a.Day,
    //                    Time = a.Time
    //                }
    //            })
    //            .ToList();

    //        return schedule ?? new List<ScheduledLecture>();
    //    }

    //    private double CalculateFitness(ScheduleChromosome chromosome, List<Course> courses, List<Hall> halls, List<FacultyMember> facultyMembers, int studentCount)
    //    {
    //        double fitness = 0;

    //        foreach (var assignment in chromosome.Assignments)
    //        {
    //            // زيادة اللياقة إذا كان الوقت مناسبًا للدكتور
    //            var professor = facultyMembers.FirstOrDefault(f => f.Id == assignment.ProfessorId);
    //            if (professor != null)
    //            {
    //                fitness += 1;
    //            }

    //            // تقليل اللياقة إذا كان هناك تضارب في الأوقات
    //            var conflicts = chromosome.Assignments
    //                .GroupBy(a => new { a.Day, a.Time, a.HallId })
    //                .Where(g => g.Count() > 1)
    //                .Count();

    //            fitness -= conflicts * 10; // عقوبة للتضارب

    //            // تقليل اللياقة إذا كانت القاعة لا تتسع لعدد الطلاب
    //            var hall = halls.FirstOrDefault(h => h.Id == assignment.HallId);
    //            if (hall != null && hall.capacity < studentCount)
    //            {
    //                fitness -= 5; // عقوبة لعدم توافق السعة
    //            }
    //        }

    //        return fitness;
    //    }

    //    private List<ScheduleChromosome> SelectBest(List<ScheduleChromosome> population, int eliteSize)
    //    {
    //        return population
    //            .OrderByDescending(c => c.Fitness)
    //            .Take(eliteSize)
    //            .ToList();
    //    }

    //    private ScheduleChromosome Crossover(ScheduleChromosome parent1, ScheduleChromosome parent2)
    //    {
    //        var child = new ScheduleChromosome();

    //        // اختيار نقطة عبور عشوائية
    //        int crossoverPoint = new Random().Next(parent1.Assignments.Count);

    //        // دمج الجينات من الأبوين
    //        for (int i = 0; i < parent1.Assignments.Count; i++)
    //        {
    //            if (i < crossoverPoint)
    //            {
    //                child.Assignments.Add(parent1.Assignments[i]);
    //            }
    //            else
    //            {
    //                child.Assignments.Add(parent2.Assignments[i]);
    //            }
    //        }

    //        return child;
    //    }

    //    private void Mutate(ScheduleChromosome chromosome, double mutationRate, List<Hall> halls, List<string> days)
    //    {
    //        var random = new Random();

    //        foreach (var assignment in chromosome.Assignments)
    //        {
    //            if (random.NextDouble() < mutationRate)
    //            {
    //                // تغيير القاعة والوقت بشكل عشوائي
    //                var hall = halls[random.Next(halls.Count)];
    //                var hallTime = hall.HallTimes[random.Next(hall.HallTimes.Count)];

    //                assignment.HallId = hall.Id;
    //                assignment.Day = days[random.Next(days.Count)];
    //                assignment.Time = hallTime.Time;
    //            }
    //        }
    //    }
    //}
}

