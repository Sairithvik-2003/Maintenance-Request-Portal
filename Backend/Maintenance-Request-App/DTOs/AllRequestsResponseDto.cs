namespace Maintenance_Request_App.DTOs
{
    public class AllRequestsResponseDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = "Uncategorized"; //  Default if category is missing
        public string Title { get; set; } = null!;
        public string ApartmentNumber { get; set; } = null!;
        public string ResidentName { get; set; } = "No User"; //  Displays resident name
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public string AssignedTo { get; set; } = "Not Assigned"; //  Shows staff name or "Not Assigned"
    }
}
