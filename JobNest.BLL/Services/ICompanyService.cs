using System.Collections.Generic;
using System.Threading.Tasks;
using JobNest.BLL.DTOs;

namespace JobNest.BLL.Services
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
        Task<CompanyDto?> GetCompanyByIdAsync(int id);
        Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto dto);
    }
}
