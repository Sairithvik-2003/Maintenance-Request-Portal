using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategories();
        Task<Category?> CreateCategory(CategoryRequestDto categoryDto);
        Task<Category?> UpdateCategory(int id, CategoryUpdateDto categoryDto); //  Accept DTO for update
        Task<bool> DeleteCategory(int id); //  Delete category by ID
    }
}
