using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobNest.BLL.DTOs;
using JobNest.DAL.Data;
using JobNest.DAL.Entities;

namespace JobNest.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly JobNestDbContext _context;

        public CategoryService(JobNestDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    IconName = c.IconName,
                    JobCount = c.JobPosts.Count(j => j.IsActive)
                })
                .ToListAsync();
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var c = await _context.Categories
                .Include(c => c.JobPosts)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (c == null) return null;

            return new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IconName = c.IconName,
                JobCount = c.JobPosts.Count(j => j.IsActive)
            };
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IconName = dto.IconName,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IconName = category.IconName,
                JobCount = 0
            };
        }
    }
}
