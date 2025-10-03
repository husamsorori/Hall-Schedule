namespace Hall_Schedule.Models
{
    public class Users
    {
        public int Id { get; set; }
        public required string User_name { get; set; }
        public required string Password { get; set; }
        public required string User_type { get; set; }
    }
}
