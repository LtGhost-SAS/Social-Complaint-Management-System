using AutoMapper;
using CCMS.BLL.DTOs;
using CCMS.BLL.Interfaces;
using CCMS.DAL.Interfaces;
using CCMS.DAL.Models;

namespace CCMS.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(
            IRepository<Category> categoryRepository,
            IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public List<CategoryDTO> GetAllCategories()
        {
            var categories = _categoryRepository.GetAll();

            return _mapper.Map<List<CategoryDTO>>(categories);
        }

        public CategoryDTO? GetCategoryById(int id)
        {
            var category = _categoryRepository.GetById(id);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDTO>(category);
        }

        public void AddCategory(CategoryCreateDTO categoryDTO)
        {
            var category = _mapper.Map<Category>(categoryDTO);

            _categoryRepository.Add(category);
            _categoryRepository.Save();
        }

        public void UpdateCategory(int id, CategoryUpdateDTO categoryDTO)
        {
            var category = _categoryRepository.GetById(id);

            if (category == null)
                throw new Exception("Category not found.");

            _mapper.Map(categoryDTO, category);

            _categoryRepository.Update(category);
            _categoryRepository.Save();
        }

        public void DeleteCategory(int id)
        {
            var category = _categoryRepository.GetById(id);

            if (category == null)
                throw new Exception("Category not found.");

            _categoryRepository.Delete(category);
            _categoryRepository.Save();
        }
    }
}