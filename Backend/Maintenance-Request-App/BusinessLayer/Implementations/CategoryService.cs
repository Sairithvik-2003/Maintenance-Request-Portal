using Maintenance_Request_App.BusinessLayer.Interfaces;
using Maintenance_Request_App.DataAccessLayer.Interfaces;
using Maintenance_Request_App.DTOs;
using Maintenance_Request_App.Models;

namespace Maintenance_Request_App.BusinessLayer.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<List<Category>> GetAllCategories()
        {
            try
            {
                var categories = await _categoryRepository.GetAllCategories();

                if (categories == null || categories.Count == 0)
                    throw new Exception("No categories available.");

                return categories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching categories: {ex.Message}");
                return new List<Category>(); // Return empty list on failure
            }
        }
        public async Task<Category?> CreateCategory(CategoryRequestDto categoryDto)
        {
            try
            {
                //  Ensure category name is unique
                if (await _categoryRepository.CategoryExists(categoryDto.Name))
                    throw new Exception("Category name already exists.");

                var category = new Category
                {
                    Name = categoryDto.Name,
                    CreatedAt = DateTime.Now //  Auto-populated timestamp
                };

                return await _categoryRepository.CreateCategory(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating category: {ex.Message}");
                return null;
            }
        }
        public async Task<Category?> UpdateCategory(int id, CategoryUpdateDto categoryDto)
        {
            try
            {
                var category = await _categoryRepository.GetCategoryById(id);
                if (category == null)
                    throw new Exception("Category not found.");

                //  Update category properties
                category.Name = categoryDto.Name;

                return await _categoryRepository.UpdateCategory(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating category: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> DeleteCategory(int id)
        {
            try
            {
                var category = await _categoryRepository.GetCategoryById(id); //  Reuse existing method
                if (category == null)
                    return false; //  Return false if category doesn't exist

                return await _categoryRepository.DeleteCategory(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
                return false;
            }
        }
    }
}
