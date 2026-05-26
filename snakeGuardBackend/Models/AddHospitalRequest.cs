namespace snakeGuardBackend.DTOs
{
    public class AddHospitalRequest
    {
        public string? name { get; set; }

        public string? image { get; set; }

        public decimal lat { get; set; }

        public decimal @long { get; set; }

        public string? phone1 { get; set; }

        public string? phone2 { get; set; }
    }
}