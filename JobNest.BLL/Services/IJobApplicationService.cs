using System.Collections.Generic;
using System.Threading.Tasks;
using JobNest.BLL.DTOs;
using JobNest.DAL.Entities;

namespace JobNest.BLL.Services
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<JobApplicationDto>> GetApplicationsByJobIdAsync(int jobPostId);
        Task<IEnumerable<JobApplicationDto>> GetApplicationsBySeekerIdAsync(int seekerId);
        Task<JobApplicationDto> ApplyForJobAsync(CreateJobApplicationDto dto);
        Task<bool> UpdateApplicationStatusAsync(int applicationId, ApplicationStatus status);
    }
}
