using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobNest.BLL.DTOs;
using JobNest.DAL.Data;

namespace JobNest.BLL.Services
{
    public class SkillService : ISkillService
    {
        private readonly JobNestDbContext _context;

        public SkillService(JobNestDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SkillDto>> GetAllSkillsAsync()
        {
            return await _context.Skills
                .AsNoTracking()
                .Select(s => new SkillDto
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .ToListAsync();
        }
    }
}
