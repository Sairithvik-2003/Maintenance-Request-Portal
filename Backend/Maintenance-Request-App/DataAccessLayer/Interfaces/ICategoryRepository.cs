using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.DataAccessLayer.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllCategories();
        Task<bool> CategoryExists(string name); //  Check if category name is taken
        Task<Category?> CreateCategory(Category category);
        Task<Category?> GetCategoryById(int id); //  Fetch existing category
        Task<Category?> UpdateCategory(Category category); //  Update category
        Task<bool> DeleteCategory(Category category); //  Delete category
    }
}
