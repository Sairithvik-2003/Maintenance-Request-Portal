using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DTOs
{
    public class MaintenanceRequestReportDto
    {
        public int Id { get; set; }
        public int ResidentId { get; set; }
        public string ResidentName { get; set; } = "Unknown Resident"; //  If null, default response
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; } = "Uncategorised"; //  If null, default response
        public string Title { get; set; }
        public string Description { get; set; }
        public string ApartmentNumber { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? AssignedTo { get; set; }
        public string AssignedStaffName { get; set; } = "Not Assigned"; // ✅ Default for unassigned staff
        public List<WorkNote>? WorkNotes { get; set; }
        public Feedback? Feedback { get; set; }
    }

}
