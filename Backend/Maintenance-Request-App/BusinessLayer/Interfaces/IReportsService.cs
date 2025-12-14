using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface IReportsService
    {
        Task<IEnumerable<MaintenanceRequestReportDto>> GetOverdueRequests();

        Task<IEnumerable<MaintenanceRequestReportDto>> GetCompletedRequests();

        Task<object> GetDashboardSummary();
    }
}
