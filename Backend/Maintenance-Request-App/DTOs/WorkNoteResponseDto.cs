namespace Maintenance_Request_App.DTOs
{
    public class WorkNoteResponseDto
    {
        public int Id { get; set; }
        public string StaffName { get; set; } = null!;
        public string Note { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
