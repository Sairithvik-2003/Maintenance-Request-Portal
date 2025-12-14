using Maintenance_Request_App.Data;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Maintenance_Request_App.DataAccessLayer.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly MaintenanceRequestDbContext _dbContext;

        public CategoryRepository(MaintenanceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Category>> GetAllCategories()
        {
            try
            {
                var categories = await _dbContext.Categories
                                    .OrderBy(c => c.Name) //  Sort by name alphabetically
                                    .ToListAsync();

                return categories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving categories from database: {ex.Message}");
                return new List<Category>(); // Return empty list on failure
            }
        }
        public async Task<bool> CategoryExists(string name)
        {
            try
            {
                return await _dbContext.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower()); // 🔥 Case-insensitive check
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking category existence: {ex.Message}");
                return false; //  Return false in case of failure
            }
        }
        public async Task<Category?> CreateCategory(Category category)
        {
            try
            {
                _dbContext.Categories.Add(category);
                await _dbContext.SaveChangesAsync();
                return category;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding category to database: {ex.Message}");
                return null;
            }
        }
        public async Task<Category?> GetCategoryById(int id)
        {
            try
            {
                return await _dbContext.Categories.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving category: {ex.Message}");
                return null;
            }
        }

        public async Task<Category?> UpdateCategory(Category category)
        {
            try
            {
                _dbContext.Categories.Update(category);
                await _dbContext.SaveChangesAsync();
                return category;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating category in database: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> DeleteCategory(Category category)
        {
            try
            {
                _dbContext.Categories.Remove(category);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category from database: {ex.Message}");
                return false;
            }
        }
    }
}
