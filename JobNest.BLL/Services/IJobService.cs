using System.Collections.Generic;
using System.Threading.Tasks;
using JobNest.BLL.DTOs;
using JobNest.DAL.Entities;

namespace JobNest.BLL.Services
{
    public interface IJobService
    {
        Task<IEnumerable<JobPostDto>> GetAllJobsAsync(string? search = null, int? categoryId = null, JobType? jobType = null);
        Task<JobPostDto?> GetJobByIdAsync(int id);
        Task<JobPostDto> CreateJobAsync(CreateJobPostDto dto);
        Task<bool> DeleteJobAsync(int id);
    }
}
