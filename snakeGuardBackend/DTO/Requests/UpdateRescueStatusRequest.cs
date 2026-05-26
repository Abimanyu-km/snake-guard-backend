namespace snakeGuardBackend.DTOs
{
    public class UpdateRescueStatusRequest
    {
        public int rid { get; set; }   // rescue id

        public string? status { get; set; } // APPROVED / REJECTED / COMPLETED
    }
}