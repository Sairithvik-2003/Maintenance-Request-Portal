using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface IUserService
    {
        Task<User?> RegisterUser(RegisterRequestDto request);

        Task<User?> GetActiveUserByEmail(string email); //  Use this instead of `GetUserByEmail()`
        Task<string?> LoginUser(LoginRequestDto request); //  Now ensures login works only for approved users

        Task<User?> GetCurrentUser(string email);

        Task<List<User>> GetAllUsers();

        Task<User?> GetUserById(int userId);

        Task<User?> CreateUser(UserCreationRequestDto request);

        Task<User?> UpdateUser(int userId, UserUpdateRequestDto request);

        Task<bool> DeleteUser(int userId);

        Task<List<User>> GetPendingStaff();

        Task<bool> ApproveStaff(int userId);

        Task<bool> RejectStaff(int userId);

        Task<List<StaffResponseDto>> GetAvailableStaff();

        Task<bool> UpdateUserStatus(int userId, string newStatus); //  New method
    }
}
