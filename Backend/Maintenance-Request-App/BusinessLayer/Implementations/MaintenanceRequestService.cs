using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Implementations
{
    public class MaintenanceRequestService : IMaintenanceRequestService
    {
        private readonly IMaintenanceRequestRepository _requestRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICategoryRepository _categoryRepository;

        public MaintenanceRequestService(IMaintenanceRequestRepository requestRepository, IUserRepository userRepository, ICategoryRepository categoryRepository)
        {
            _requestRepository = requestRepository;
            _userRepository = userRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<MaintenanceRequest?> SubmitRequest(MaintenanceRequestDto requestDto, string residentEmail)
        {
            try
            {
                var resident = await _userRepository.GetActiveUserByEmail(residentEmail);
                if (resident == null || resident.Role.ToLower() != "resident")
                    throw new Exception("Unauthorized request submission.");

                //  Validate category existence
                var category = await _categoryRepository.GetCategoryById(requestDto.CategoryId);
                if (category == null)
                    throw new Exception("Invalid category ID.");

                var request = new MaintenanceRequest
                {
                    ResidentId = resident.Id,
                    Title = requestDto.Title,
                    Description = requestDto.Description,
                    CategoryId = requestDto.CategoryId,
                    ApartmentNumber = requestDto.ApartmentNumber,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };

                return await _requestRepository.CreateRequest(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in request submission: {ex.Message}");
                return null;
            }
        }

        public async Task<List<MaintenanceRequestResponseDto>> GetResidentRequests(string residentEmail)
        {
            try
            {
                var resident = await _userRepository.GetActiveUserByEmail(residentEmail);
                if (resident == null || resident.Role.ToLower() != "resident")
                    throw new Exception("Unauthorized access.");

                var requests = await _requestRepository.GetRequestsByResidentId(resident.Id);

                return requests.Select(request => new MaintenanceRequestResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = request.AssignedStaff != null ? request.AssignedStaff.Name : "Not Assigned" //  Updated logic
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching resident requests: {ex.Message}");
                return new List<MaintenanceRequestResponseDto>(); //  Return empty list if an error occurs
            }
        }

        public async Task<MaintenanceRequestResponseDto?> UpdateRequest(int requestId, string residentEmail, MaintenanceRequestUpdateDto updateDto)
        {
            try
            {
                var resident = await _userRepository.GetActiveUserByEmail(residentEmail);
                if (resident == null || resident.Role.ToLower() != "resident")
                    throw new Exception("Unauthorized request update.");

                var request = await _requestRepository.GetRequestById(requestId);
                if (request == null || request.ResidentId != resident.Id)
                    throw new Exception("Request not found or unauthorized access.");

                if (request.Status.ToLower() != "pending")
                    throw new Exception("Only pending requests can be updated.");

                //  Corrected `CategoryId` check (removed `.HasValue`)
                if (request.CategoryId == null && updateDto.CategoryId != null)
                    throw new Exception("Category cannot be updated because it is unset in the database.");

                var category = await _categoryRepository.GetCategoryById(updateDto.CategoryId);
                if (category == null)
                    throw new Exception("Invalid category ID.");

                //  Ensure `ApartmentNumber` is never null or empty
                if (string.IsNullOrEmpty(updateDto.ApartmentNumber))
                    throw new Exception("ApartmentNumber cannot be empty.");

                request.Title = updateDto.Title;
                request.Description = updateDto.Description;
                request.ApartmentNumber = updateDto.ApartmentNumber;

                if (request.CategoryId != null) //  Allow category update only if it is NOT null
                {
                    request.CategoryId = updateDto.CategoryId;
                }

                var updatedRequest = await _requestRepository.UpdateRequest(request);

                return new MaintenanceRequestResponseDto
                {
                    Id = updatedRequest.Id,
                    Title = updatedRequest.Title,
                    CategoryName = updatedRequest.Category != null ? updatedRequest.Category.Name : "Uncategorized",
                    ApartmentNumber = updatedRequest.ApartmentNumber,
                    Status = updatedRequest.Status,
                    CreatedAt = updatedRequest.CreatedAt
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating request: {ex.Message}");
                throw new Exception("Failed to update request. Please try again.");
            }
        }

        public async Task<bool> DeleteRequest(int requestId, string residentEmail)
        {
            try
            {
                var resident = await _userRepository.GetActiveUserByEmail(residentEmail);
                if (resident == null || resident.Role.ToLower() != "resident")
                    throw new Exception("Unauthorized request deletion.");

                var request = await _requestRepository.GetRequestForDeletion(requestId);
                if (request == null || request.ResidentId != resident.Id)
                    throw new Exception("Request not found or unauthorized access.");

                if (request.Status.ToLower() != "pending")
                    throw new Exception("Only pending requests can be deleted.");

                return await _requestRepository.DeleteRequest(request); //  Remove request from DB
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting request: {ex.Message}");
                throw new Exception("Failed to delete request. Please try again.");
            }
        }


        public async Task<List<AllRequestsResponseDto>> GetAllRequests()
        {
            try
            {
                var requests = await _requestRepository.GetAllRequests();

                if (requests == null || !requests.Any())
                    throw new Exception("No maintenance requests found.");

                return requests.Select(request => new AllRequestsResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    ResidentName = request.Resident != null ? request.Resident.Name : "No User",
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = request.AssignedStaff != null ? request.AssignedStaff.Name : "Not Assigned" //  Updated logic
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all requests: {ex.Message}");
                throw new Exception("An unexpected error occurred while retrieving requests. Please contact support.");
            }
        }


        public async Task<List<AllRequestsResponseDto>> GetRequestsByCategory(int categoryId)
        {
            try
            {
                var requests = await _requestRepository.GetRequestsByCategory(categoryId);

                if (requests == null || !requests.Any())
                    throw new Exception("No maintenance requests found for this category.");

                return requests.Select(request => new AllRequestsResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    ResidentName = request.Resident != null ? request.Resident.Name : "No User",
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = request.AssignedStaff != null ? request.AssignedStaff.Name : "Not Assigned" //  Updated logic
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests by category: {ex.Message}");
                throw new Exception("Failed to retrieve maintenance requests. Please try again.");
            }
        }


        public async Task<List<AllRequestsResponseDto>> GetRequestsByStatus(string status)
        {
            try
            {
                //  Define valid statuses
                var validStatuses = new List<string> { "assigned", "pending", "inprogress", "completed", "cancelled" };

                //  Check if the provided status is valid
                if (!validStatuses.Contains(status.ToLower()))
                    throw new Exception("These are the statuses: Assigned, Pending, InProgress, Completed, Cancelled");

                var requests = await _requestRepository.GetRequestsByStatus(status.ToLower());

                if (requests == null || !requests.Any())
                    throw new Exception("No maintenance requests found with the given status.");

                return requests.Select(request => new AllRequestsResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    ResidentName = request.Resident != null ? request.Resident.Name : "No User",
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = request.AssignedStaff != null ? request.AssignedStaff.Name : "Not Assigned"
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests by status: {ex.Message}");
                throw new Exception(ex.Message); //  Return meaningful error message
            }
        }


        public async Task<List<AllRequestsResponseDto>> GetRequestsByApartment(string apartmentNumber)
        {
            try
            {
                var requests = await _requestRepository.GetRequestsByApartment(apartmentNumber);

                if (requests == null || !requests.Any())
                    throw new Exception("No maintenance requests found for this apartment.");

                return requests.Select(request => new AllRequestsResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    ResidentName = request.Resident != null ? request.Resident.Name : "No User",
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = request.AssignedStaff != null ? request.AssignedStaff.Name : "Not Assigned" //  Updated logic
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance requests by apartment: {ex.Message}");
                throw new Exception("Failed to retrieve maintenance requests. Please try again.");
            }
        }


        public async Task<MaintenanceRequest?> GetRequestDetailsById(int requestId)
        {
            try
            {
                var request = await _requestRepository.GetRequestDetailsById(requestId);

                if (request == null)
                    throw new KeyNotFoundException($"No maintenance request found with ID: {requestId}");

                return request;
            }
            catch (KeyNotFoundException knfEx)
            {
                Console.WriteLine($"Request not found: {knfEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching maintenance request details: {ex.Message}");
                throw new Exception("An unexpected error occurred while retrieving the request. Please contact support.");
            }
        }

        public async Task<bool> AssignRequestToStaff(int requestId, int staffId)
        {
            try
            {
                var request = await _requestRepository.GetRequestDetailsById(requestId);
                if (request == null)
                {
                    throw new Exception("Request not found.");
                }
                else if (request.Status.ToLower() == "completed" && request.AssignedTo == null) //  Check if completed & staff is null
                {
                    throw new Exception("Request is completed, but no assigned staff exists. The previous staff account may have been deleted.");
                }
                else if (request.AssignedTo.HasValue)
                {
                    throw new Exception("Request is already assigned.");
                }
                else
                {
                    var staff = await _userRepository.GetUserById(staffId);
                    if (staff == null || staff.Role.ToLower() != "staff" || staff.Status.ToLower() != "active")
                    {
                        throw new Exception("Invalid or inactive staff member.");
                    }
                    else
                    {
                        return await _requestRepository.AssignRequestToStaff(requestId, staffId);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning request to staff: {ex.Message}");
                return false;
            }
        }


        public async Task<bool> ChangeRequestStatus(int requestId, string newStatus, string userEmail)
        {
            try
            {
                newStatus = newStatus.ToLower(); //  Convert input to lowercase for validation

                var request = await _requestRepository.FindRequestById(requestId);
                if (request == null)
                    throw new KeyNotFoundException("Request not found.");

                var user = await _userRepository.GetActiveUserByEmail(userEmail);
                if (user == null)
                    throw new UnauthorizedAccessException("Invalid user.");

                //  First validate whether the correct person is inputting the data
                if (user.Role.ToLower() == "staff")
                {
                    if (request.AssignedTo == null || request.AssignedTo != user.Id)
                    {
                        throw new UnauthorizedAccessException("Only the assigned staff can update the request status.");
                    }
                }
                else if (user.Role.ToLower() == "admin")
                {
                    if (request.AssignedTo == null)
                    {
                        throw new UnauthorizedAccessException("Admin cannot change the status if no staff is assigned.");
                    }
                }

                //  Define valid statuses (stored in proper format)
                var validStatuses = new Dictionary<string, string>
        {
            { "pending", "Pending" },
            { "inprogress", "InProgress" },
            { "completed", "Completed" },
            { "cancel", "Cancelled" } //  Convert "Cancel" to "Cancelled" for database storage
        };

                //  Check if the provided status is valid
                if (!validStatuses.ContainsKey(newStatus))
                    throw new ArgumentException("Allowed statuses: Pending, InProgress, Completed, Cancel");

                //  Convert input to proper format for storage
                string formattedStatus = validStatuses[newStatus];

                //  Prevent status change from "Completed" after 24 hours
                if (request.Status == "Completed" && (DateTime.UtcNow - request.UpdatedAt).TotalHours >= 24)
                {
                    throw new InvalidOperationException("Request status has been 'Completed' for more than a day and cannot be changed.");
                }

                //  Staff-specific restrictions: Can only change "Assigned" to "Cancelled"
                if (user.Role.ToLower() == "staff")
                {
                    if (formattedStatus == "Cancelled")
                    {
                        if (request.Status != "Assigned")
                        {
                            throw new UnauthorizedAccessException("Staff can only cancel requests that are currently 'Assigned'.");
                        }
                        else
                        {
                            request.Status = "Cancelled"; //  Allow cancellation
                            request.AssignedTo = null; //  Set AssignedTo to null when cancelled
                        }
                    }
                    else
                    {
                        //  NEW FIX: Once cancelled, staff cannot update the request anymore
                        if (request.Status == "Cancelled")
                        {
                            throw new UnauthorizedAccessException("Cancelled requests cannot be updated by staff.");
                        }

                        request.Status = formattedStatus; //  Allow status update
                    }
                }
                else
                {
                    //  Admin can update any status freely (except when `AssignedTo` is `null`)
                    request.Status = formattedStatus;
                }

                return await _requestRepository.UpdateRequestStatus(requestId, request.Status);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error changing request status: {ex.Message}");
                throw new Exception("An unexpected error occurred while updating the request status. Please contact support.");
            }
        }


        public async Task<List<AllRequestsResponseDto>> GetAssignedRequests(string staffEmail)
        {
            try
            {
                var staff = await _userRepository.GetActiveUserByEmail(staffEmail);
                if (staff == null || staff.Role.ToLower() != "staff")
                    throw new UnauthorizedAccessException("Unauthorized access.");

                var requests = await _requestRepository.GetAssignedRequests(staff.Id);

                return requests.Select(request => new AllRequestsResponseDto
                {
                    Id = request.Id,
                    Title = request.Title,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    ApartmentNumber = request.ApartmentNumber,
                    ResidentName = request.Resident != null ? request.Resident.Name : "No User",
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = staff.Name //  Show assigned staff name
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching assigned requests: {ex.Message}");
                return new List<AllRequestsResponseDto>();
            }
        }

        public async Task<MaintenanceRequestResponseDto?> FetchRequestById(int requestId, string userEmail) //  New method name
        {
            try
            {
                var user = await _userRepository.GetActiveUserByEmail(userEmail);
                if (user == null)
                {
                    throw new UnauthorizedAccessException("Invalid user.");
                }

                var request = await _requestRepository.FetchRequestById(requestId);
                if (request == null)
                {
                    return null; //  If request doesn't exist, return null
                }

                //  Staff can only view their assigned requests
                if (user.Role.ToLower() == "staff" && (request.AssignedTo == null || request.AssignedTo != user.Id))
                {
                    throw new UnauthorizedAccessException("You are not authorized to view this request."); //  Return Forbidden instead of allowing access
                }

                return new MaintenanceRequestResponseDto
                {
                    Id = request.Id,
                    CategoryName = request.Category != null ? request.Category.Name : "Uncategorized",
                    Title = request.Title,
                    ApartmentNumber = request.ApartmentNumber,
                    Status = request.Status,
                    CreatedAt = request.CreatedAt,
                    AssignedTo = request.AssignedStaff != null ? request.AssignedStaff.Name : "Not Assigned"
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw; //  Ensure exception is properly handled in the controller
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching request by ID: {ex.Message}");
                return null;
            }
        }


    }
}
