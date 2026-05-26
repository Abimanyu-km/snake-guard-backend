namespace snakeGuardBackend.DTOs
{
    public class UpdateAvailabilityRequest
    {
        public int cid { get; set; }

        public decimal lat { get; set; }

        public decimal @long { get; set; }

        public string? availability { get; set; }
    }
}