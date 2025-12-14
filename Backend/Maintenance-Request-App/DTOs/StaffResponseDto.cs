namespace Maintenance_Request_App.DTOs
{
    public class StaffResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int AssignedRequestCount { get; set; } = 0; //  Tracks the number of assigned requests
    }
}
