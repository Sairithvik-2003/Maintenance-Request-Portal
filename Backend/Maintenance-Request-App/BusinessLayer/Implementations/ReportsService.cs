using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Implementations
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepository _reportsRepository;

        public ReportsService(IReportsRepository reportsRepository)
        {
            _reportsRepository = reportsRepository;
        }

        public async Task<IEnumerable<MaintenanceRequestReportDto>> GetOverdueRequests()
        {
            try
            {
                return await _reportsRepository.GetOverdueRequests();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching overdue requests: {ex.Message}");
                return Enumerable.Empty<MaintenanceRequestReportDto>();
            }
        }

        public async Task<IEnumerable<MaintenanceRequestReportDto>> GetCompletedRequests()
        {
            try
            {
                return await _reportsRepository.GetCompletedRequests();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching completed requests: {ex.Message}");
                return Enumerable.Empty<MaintenanceRequestReportDto>();
            }
        }

        public async Task<object> GetDashboardSummary()
        {
            try
            {
                return await _reportsRepository.GetDashboardSummary();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching dashboard summary: {ex.Message}");
                return new { Error = "Failed to retrieve summary." };
            }
        }
    }
}
