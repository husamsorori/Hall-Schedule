using Hall_Schedule.Models;
using hall_schuiling.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hall_Schedule.Data;

public class ApplicstionDbContext : IdentityDbContext<IdentityUser>
{
	public ApplicstionDbContext(DbContextOptions<ApplicstionDbContext> options)
		: base(options)
	{

	}
	
	public DbSet<Building> Buildings { get; set; }
	public DbSet<College> Colleges { get; set; }
	public DbSet<Course> Courses { get; set; }
	public DbSet<Cource_Teacher> Cource_Teachers { get; set; }
    //public DbSet<CourseTime> CourseTimes { get; set; }
	public DbSet<Department> Departments { get; set; }
	public DbSet<FacultyMember> FacultyMembers { get; set; }
	public DbSet<FacultyMembersTime> FacultyMembersTimes { get; set; }
	public DbSet<FecultyMemberOfTheGroup> FecultyMemberOfTheGroups { get; set; }
	public DbSet<Specializ_course> Specializ_Courses { get; set; }
	public DbSet<Group> Groups { get; set; }
	public DbSet<Hall> Halls { get; set; }
	public DbSet<HallTime> HallTimes { get; set; }
	//public DbSet<LectureSchedule> LectureSchedules { get; set; }
	//public DbSet<LectureScheduleDetails> LectureScheduleDetailss { get; set; }
	////public DbSet<Level> Levels { get; set; }
 //    public DbSet<Reservation> Reservations { get; set; }
	//public DbSet<Semester> Semesters { get; set; }

	public DbSet<Specialization> Specializations { get; set; }
	//public DbSet<SpecializationDay> SpecializationDays { get; set; }
	public DbSet<Student> Students { get; set; }
	public DbSet<Users> Userses { get; set; }
	public DbSet<Table> Tables { get; set; }
	public DbSet<Facility_info> Facility_Infos { get; set; }
	public DbSet<Table_work> Table_Works { get; set; }
	public DbSet<Table_work_Hall> Table_Work_Halls { get; set; }





	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		
	}

public DbSet<Hall_Schedule.Models.Table> Table { get; set; } = default!;

}
