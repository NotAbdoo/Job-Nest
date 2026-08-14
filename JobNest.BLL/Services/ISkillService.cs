using System.Collections.Generic;
using System.Threading.Tasks;
using JobNest.BLL.DTOs;

namespace JobNest.BLL.Services
{
    public interface ISkillService
    {
        Task<IEnumerable<SkillDto>> GetAllSkillsAsync();
    }
}
