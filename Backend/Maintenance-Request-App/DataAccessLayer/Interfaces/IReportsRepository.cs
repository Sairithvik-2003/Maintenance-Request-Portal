using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DataAccessLayer.Interfaces
{
    public interface IReportsRepository
    {
        Task<IEnumerable<MaintenanceRequestReportDto>> GetOverdueRequests();

        Task<IEnumerable<MaintenanceRequestReportDto>> GetCompletedRequests();

        Task<object> GetDashboardSummary();
    }

}
