using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Maintenance_Request_App.Helper_Class;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.BusinessLayer.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public UserService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<User?> RegisterUser(RegisterRequestDto request)
        {
            try
            {
                //  Ensure role validation (convert to lowercase for consistency)
                var role = request.Role.ToLower();
                if (role != "resident" && role != "staff")
                    throw new ArgumentException("Invalid role. Only 'resident' and 'staff' are allowed.");

                //  Convert email to lowercase and validate format
                string email = request.Email.ToLower();
                if (!IsValidEmail(email))
                    throw new ArgumentException("Invalid email format.");

                //  Check if email exists
                if (await _userRepository.EmailExists(email))
                    throw new Exception("Email already exists.");

                var passwordHash = HashPassword(request.Password);

                var user = new User
                {
                    Name = request.Name,
                    Email = email, //  Store email in lowercase
                    PasswordHash = passwordHash,
                    Role = role, //  Store role in lowercase
                    Status = role == "staff" ? "pendingapproval" : "active" //  Consistent status format
                };

                return await _userRepository.CreateUser(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in user registration: {ex.Message}");
                return null;
            }
        }
        //  Your email validation logic
        public static bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!Regex.IsMatch(email, pattern))
            {
                return false;
            }

            string[] parts = email.Split('@');
            string domain = parts[1];
            if (domain.Contains(".."))
            {
                return false;
            }

            return true;
        }
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(sha256.ComputeHash(bytes));
        }
        
        public async Task<User?> GetActiveUserByEmail(string email)
        {
            try
            {
                return await _userRepository.GetActiveUserByEmail(email);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching active user: {ex.Message}");
                return null;
            }
        }
        public async Task<string?> LoginUser(LoginRequestDto request)
        {
            try
            {
                var user = await _userRepository.GetActiveUserByEmail(request.Email); //  Fetch only approved users

                if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                    throw new Exception("Invalid email or password."); //  Block unauthorized login

                //  Block login if user is "PendingApproval"
                if (user.Role.ToLower() == "staff" && user.Status.ToLower() == "pendingapproval")
                    throw new Exception("Your account is pending approval. Please wait for admin approval."); // 🔒 Prevents token issuance

                //  NEW: Block login for deactivated users (resident & staff)
                if (user.Status.ToLower() == "deactivated")
                    throw new Exception("Your account has been deactivated by the admin. Contact support.");

                return _tokenService.GenerateToken(user); //  Only active users receive tokens
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in login service: {ex.Message}");
                return null; //  Ensures no token is issued on failure
            }
        }
        private bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                using var sha256 = SHA256.Create();
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = Convert.ToBase64String(sha256.ComputeHash(bytes));
                return hash == storedHash;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error verifying password: {ex.Message}");
                return false;
            }
        }

        public async Task<User?> GetCurrentUser(string email)
        {
            try
            {
                return await _userRepository.GetActiveUserByEmail(email);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching current user: {ex.Message}");
                return null;
            }
        }

        public async Task<List<User>> GetAllUsers()
        {
            try
            {
                return await _userRepository.GetAllUsers();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all users: {ex.Message}");
                return new List<User>(); // Return an empty list if an error occurs
            }
        }

        public async Task<User?> GetUserById(int userId)
        {
            try
            {
                return await _userRepository.GetUserById(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching user by ID: {ex.Message}");
                return null;
            }
        }

        public async Task<User?> CreateUser(UserCreationRequestDto request)
        {
            try
            {
                var validRoles = new[] { "resident", "staff", "admin" };
                if (!validRoles.Contains(request.Role.ToLower()))
                    throw new ArgumentException("Invalid role. Allowed roles: 'resident', 'staff', 'admin'.");

                string email = request.Email.ToLower();
                if (!ValidationHelper.IsValidEmail(email)) //  Calls helper method
                    throw new ArgumentException("Invalid email format.");

                if (await _userRepository.EmailExists(email))
                    throw new Exception("Email already exists.");

                var passwordHash = ValidationHelper.HashPassword(request.Password); //  Calls helper method

                var user = new User
                {
                    Name = request.Name,
                    Email = email,
                    PasswordHash = passwordHash,
                    Role = request.Role.ToLower(),
                    Status = request.Role.ToLower() == "staff" ? "PendingApproval" : "Active"
                };

                return await _userRepository.CreateUser(user);
            }
            catch (ArgumentException argEx)
            {
                Console.WriteLine($"Validation error: {argEx.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating user in service layer: {ex.Message}");
                return null;
            }
        }

        public async Task<User?> UpdateUser(int userId, UserUpdateRequestDto request)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                    throw new Exception("User not found.");

                //  Prevent updates if the user is not "Active"
                if (user.Status.ToLower() != "active")
                    throw new Exception("User account is not active. Updates are only allowed for active accounts.");

                var validRoles = new[] { "resident", "staff", "admin" };
                if (!validRoles.Contains(request.Role.ToLower()))
                    throw new ArgumentException("Invalid role. Allowed roles: 'resident', 'staff', 'admin'.");

                string email = request.Email.ToLower();
                if (!ValidationHelper.IsValidEmail(email)) //  Email validation check
                    throw new ArgumentException("Invalid email format.");

                user.Name = request.Name;
                user.Email = email; //  Store email in lowercase
                user.Role = request.Role.ToLower();

                return await _userRepository.UpdateUser(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user: {ex.Message}");
                return null;
            }
        }


        public async Task<bool> DeleteUser(int userId)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                    throw new Exception($"User with ID {userId} not found.");

                //  Prevent deletion of other admins
                if (user.Role.ToLower() == "admin")
                    throw new Exception("Admins cannot delete other admins.");

                return await _userRepository.DeleteUser(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user: {ex.Message}");
                return false;
            }
        }

        public async Task<List<User>> GetPendingStaff()
        {
            try
            {
                return await _userRepository.GetPendingStaff();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching pending staff: {ex.Message}");
                return new List<User>(); // Return an empty list if an error occurs
            }
        }

        public async Task<bool> ApproveStaff(int userId)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                    throw new Exception($"User with ID {userId} not found.");

                //  Ensure only pending staff accounts can be approved
                if (user.Role.ToLower() != "staff" || user.Status.ToLower() != "pendingapproval")
                    throw new Exception("Only pending staff accounts can be approved.");

                user.Status = "Active"; //  Approve staff

                return await _userRepository.ApproveStaff(user); //  New method call
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error approving staff: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RejectStaff(int userId)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                    throw new Exception($"User with ID {userId} not found.");

                //  Ensure only pending staff accounts can be rejected
                if (user.Role.ToLower() != "staff" || user.Status.ToLower() != "pendingapproval")
                    throw new Exception("Only pending staff accounts can be rejected.");

                return await _userRepository.RejectStaff(user); //  New method call
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error rejecting staff: {ex.Message}");
                return false;
            }
        }

        public async Task<List<StaffResponseDto>> GetAvailableStaff()
        {
            try
            {
                var staffMembers = await _userRepository.GetStaffUsers();

                if (staffMembers == null || !staffMembers.Any())
                    throw new Exception("No active staff members found.");

                var staffList = new List<StaffResponseDto>();

                foreach (var staff in staffMembers)
                {
                    var assignedCount = await _userRepository.GetAssignedRequestCount(staff.Id); //  Fix: Call repository method

                    staffList.Add(new StaffResponseDto
                    {
                        Id = staff.Id,
                        Name = staff.Name,
                        AssignedRequestCount = assignedCount
                    });
                }

                return staffList;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching active staff members: {ex.Message}");
                throw new Exception("Failed to retrieve staff members. Please try again.");
            }
        }

        public async Task<bool> UpdateUserStatus(int userId, string newStatus)
        {
            try
            {
                var user = await _userRepository.GetUserById(userId);
                if (user == null)
                    throw new Exception("User not found.");

                //  Step 1: Validate input (Only "Activate" and "Deactivate" allowed)
                if (newStatus.ToLower() != "activate" && newStatus.ToLower() != "deactivate")
                    throw new Exception("Invalid status. Allowed values: 'Activate', 'Deactivate'.");

                //  Step 2: Convert input to database format
                newStatus = newStatus.ToLower() == "activate" ? "Active" : "Deactivated";

                //  Step 3: Check role-based restrictions
                if (user.Role.ToLower() == "admin")
                {
                    if (newStatus == "Deactivated")
                        throw new Exception("Admin accounts cannot be deactivated.");

                    if (user.Status.ToLower() == "active" && newStatus == "Active")
                        throw new Exception("Admin account is already active.");
                }

                //  Step 4: Validate status transitions for staff/residents
                if (user.Role.ToLower() == "staff" || user.Role.ToLower() == "resident")
                {
                    if (user.Status.ToLower() == "active" && newStatus == "Active")
                    {
                        throw new Exception("Account is already active.");
                    }
                    else if (user.Status.ToLower() == "deactivated" && newStatus == "Active")
                    {
                        //  Allow activation
                        user.Status = "Active";
                    }
                    else if (user.Status.ToLower() == "active" && newStatus == "Deactivated")
                    {
                        //  Allow deactivation
                        user.Status = "Deactivated";
                    }
                    else
                    {
                        throw new Exception("Invalid status transition. Active accounts can be deactivated, and deactivated accounts can be activated.");
                    }
                }

                return await _userRepository.UpdateUserStatus(userId, user.Status);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user status: {ex.Message}");
                return false;
            }
        }


    }
}
