using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DataAccessLayer.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> EmailExists(string email);
        Task<User> CreateUser(User user);

        Task<User?> GetActiveUserByEmail(string email); // ✅ Use only this for login

        Task<List<User>> GetAllUsers();

        Task<User?> GetUserById(int userId);

        Task<User?> UpdateUser(User user);

        Task<bool> DeleteUser(int userId);

        Task<List<User>> GetPendingStaff();

        Task<bool> ApproveStaff(User user);

        Task<bool> RejectStaff(User user);

        Task<List<User>> GetStaffUsers();
        Task<int> GetAssignedRequestCount(int staffId); //  New method to fetch assigned request count

        Task<bool> UpdateUserStatus(int userId, string newStatus); //  New method
    }
}
