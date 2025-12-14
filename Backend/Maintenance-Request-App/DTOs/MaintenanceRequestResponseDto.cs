namespace Maintenance_Request_App.DTOs
{
    public class MaintenanceRequestResponseDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = "Uncategorized"; //  Default value if category is missing
        public string Title { get; set; } = null!;
        public string ApartmentNumber { get; set; } = null!;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public string AssignedTo { get; set; } = "Not Assigned"; //  Displays staff name or "Not Assigned"
    }
}
