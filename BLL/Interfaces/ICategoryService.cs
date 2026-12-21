using CCMS.BLL.DTOs;

namespace CCMS.BLL.Interfaces
{
    public interface ICategoryService
    {
        List<CategoryDTO> GetAllCategories();
        CategoryDTO? GetCategoryById(int id);
        void AddCategory(CategoryCreateDTO categoryDTO);
        void UpdateCategory(int id, CategoryUpdateDTO categoryDTO);
        void DeleteCategory(int id);
    }
}