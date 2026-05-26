namespace snakeGuardBackend.DTO.Requests

{
    public class RegisterRequest
    {
        public string? email { get; set; }

        public string? password { get; set; }

        public string? name { get; set; }

        public string? address { get; set; }

        public string? phone { get; set; }

        public string? utype { get; set; }

        public string? idproof { get; set; }

        public string? certificate { get; set; }
    }
}