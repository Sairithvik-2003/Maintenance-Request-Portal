namespace Maintenance_Request_App.DTOs
{
    //This response is used by the Admin
    public class WorkNoteStaffResponseDto
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        public string CategoryName { get; set; } = "Uncategorized"; //  Added category name
        public string RequestTitle { get; set; } = null!;
        public string ResidentName { get; set; } = "Unknown Resident"; //  Replaced Resident ID with Name
        public string StaffName { get; set; } = null!;
        public string Note { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
