namespace snakeGuardBackend.DTOs
{
    public class ScheduleRescueRequest
    {
        public int uid { get; set; }

        public int cid { get; set; }

        public string? location { get; set; }

        public string? siteimg { get; set; }

        // frontend sends dd-MM-yyyy
        public string? bookingdate { get; set; }

        public string? contactnumber { get; set; }
        public string? bookingTime { get; set; }

        public string? snakename { get; set; }
    }
}