using System.Collections.Generic;
using System.Threading.Tasks;
using JobNest.BLL.DTOs;

namespace JobNest.BLL.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
    }
}
