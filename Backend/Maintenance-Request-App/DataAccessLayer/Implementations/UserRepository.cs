using Maintenance_Request_App.Data;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.DataAccessLayer.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly MaintenanceRequestDbContext _dbContext;

        public UserRepository(MaintenanceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> EmailExists(string email)
        {
            try
            {
                return await _dbContext.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower()); //  Case-insensitive check
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking email existence: {ex.Message}");
                return false;
            }
        }
        public async Task<User> CreateUser(User user)
        {
            try
            {
                _dbContext.Users.Add(user);
                await _dbContext.SaveChangesAsync();
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
                throw;
            }
        }

        public async Task<User?> GetActiveUserByEmail(string email)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                    throw new Exception("User not found.");

                //  Ensure only active users are fetched
                if (user.Status == "PendingApproval")
                    throw new Exception("User account is pending approval.");

                if (user.Status == "Inactive")
                    throw new Exception("User account is inactive.");

                //  NEW: Block deactivated users
                if (user.Status == "Deactivated")
                    throw new Exception("User account has been deactivated by the admin.");

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching active user: {ex.Message}");
                return null;
            }
        }

        public async Task<List<User>> GetAllUsers()
        {
            try
            {
                return await _dbContext.Users.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all users: {ex.Message}");
                return new List<User>(); // Return empty list if an error occurs
            }
        }

        public async Task<User?> GetUserById(int userId)
        {
            try
            {
                return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching user by ID: {ex.Message}");
                return null;
            }
        }

        public async Task<User?> UpdateUser(User user)
        {
            try
            {
                _dbContext.Users.Update(user);
                await _dbContext.SaveChangesAsync();
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user in DAL: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteUser(int userId)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null)
                    return false;

                _dbContext.Users.Remove(user);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user in DAL: {ex.Message}");
                return false;
            }
        }

        public async Task<List<User>> GetPendingStaff()
        {
            try
            {
                return await _dbContext.Users
                    .Where(u => u.Role.ToLower() == "staff" && u.Status.ToLower() == "pendingapproval")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching pending staff: {ex.Message}");
                return new List<User>(); // Return an empty list if an error occurs
            }
        }

        public async Task<bool> ApproveStaff(User user)
        {
            try
            {
                user.Status = "Active"; //  Change staff status
                _dbContext.Users.Update(user);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error approving staff in DAL: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RejectStaff(User user)
        {
            try
            {
                _dbContext.Users.Remove(user); //  Delete user from DB
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error rejecting staff in DAL: {ex.Message}");
                return false;
            }
        }

        public async Task<List<User>> GetStaffUsers()
        {
            try
            {
                var staffUsers = await _dbContext.Users
                    .Where(u => u.Role.ToLower() == "staff" && u.Status.ToLower() == "active") //  Filters only active staff
                    .Include(u => u.MaintenanceRequests) //  Load all maintenance requests
                    .ToListAsync(); //  Convert to list before filtering

                //  Filter assigned requests separately
                foreach (var staff in staffUsers)
                {
                    staff.MaintenanceRequests = staff.MaintenanceRequests.Where(r => r.AssignedTo == staff.Id).ToList();
                }

                return staffUsers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching staff users: {ex.Message}");
                return new List<User>();
            }
        }
        public async Task<int> GetAssignedRequestCount(int staffId)
        {
            try
            {
                return await _dbContext.MaintenanceRequests.CountAsync(r => r.AssignedTo == staffId); //  Fix: Ensure correct count
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching assigned request count: {ex.Message}");
                return 0;
            }
        }


        public async Task<bool> UpdateUserStatus(int userId, string newStatus)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null) return false;

                user.Status = newStatus; //  Saves "Activate" as "Active" and "Deactivate" as "Deactivated"
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user status: {ex.Message}");
                return false;
            }
        }
    }
}
