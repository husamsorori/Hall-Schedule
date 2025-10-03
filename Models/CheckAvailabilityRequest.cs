using Hall_Schedule.Models;

namespace hall_schuiling.Models
{
    public class CheckAvailabilityRequest
    {
        public List<HallTime> AvailableTimes { get; set; }
        public Cource_Teacher Teacher { get; set; }
        public List<int> Halls { get; set; }
    }

}
