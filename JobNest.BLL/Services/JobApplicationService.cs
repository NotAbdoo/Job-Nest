
using Microsoft.EntityFrameworkCore;
using JobNest.BLL.DTOs;
using JobNest.DAL.Data;
using JobNest.DAL.Entities;

namespace JobNest.BLL.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly JobNestDbContext _context;

        public JobApplicationService(JobNestDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobApplicationDto>> GetApplicationsByJobIdAsync(int jobPostId)
        {
            return await _context.JobApplications
                .Include(a => a.JobSeeker)
                .Include(a => a.JobPost)
                .ThenInclude(j => j!.Company)
                .Where(a => a.JobPostId == jobPostId)
                .AsNoTracking()
                .Select(a => new JobApplicationDto
                {
                    Id = a.Id,
                    ResumeUrl = a.ResumeUrl,
                    CoverLetter = a.CoverLetter,
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    JobSeekerId = a.JobSeekerId,
                    JobSeekerName = a.JobSeeker != null ? a.JobSeeker.FullName : string.Empty,
                    JobSeekerEmail = a.JobSeeker != null ? a.JobSeeker.Email : string.Empty,
                    JobPostId = a.JobPostId,
                    JobTitle = a.JobPost != null ? a.JobPost.Title : string.Empty,
                    CompanyName = a.JobPost != null && a.JobPost.Company != null ? a.JobPost.Company.Name : string.Empty
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<JobApplicationDto>> GetApplicationsBySeekerIdAsync(int seekerId)
        {
            return await _context.JobApplications
                .Include(a => a.JobSeeker)
                .Include(a => a.JobPost)
                .ThenInclude(j => j!.Company)
                .Where(a => a.JobSeekerId == seekerId)
                .AsNoTracking()
                .Select(a => new JobApplicationDto
                {
                    Id = a.Id,
                    ResumeUrl = a.ResumeUrl,
                    CoverLetter = a.CoverLetter,
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    JobSeekerId = a.JobSeekerId,
                    JobSeekerName = a.JobSeeker != null ? a.JobSeeker.FullName : string.Empty,
                    JobSeekerEmail = a.JobSeeker != null ? a.JobSeeker.Email : string.Empty,
                    JobPostId = a.JobPostId,
                    JobTitle = a.JobPost != null ? a.JobPost.Title : string.Empty,
                    CompanyName = a.JobPost != null && a.JobPost.Company != null ? a.JobPost.Company.Name : string.Empty
                })
                .ToListAsync();
        }

        public async Task<JobApplicationDto> ApplyForJobAsync(CreateJobApplicationDto dto)
        {
            var application = new JobApplication
            {
                JobSeekerId = dto.JobSeekerId,
                JobPostId = dto.JobPostId,
                ResumeUrl = dto.ResumeUrl,
                CoverLetter = dto.CoverLetter,
                Status = ApplicationStatus.Pending,
                AppliedAt = DateTime.UtcNow
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            return new JobApplicationDto
            {
                Id = application.Id,
                ResumeUrl = application.ResumeUrl,
                CoverLetter = application.CoverLetter,
                Status = application.Status,
                AppliedAt = application.AppliedAt,
                JobSeekerId = application.JobSeekerId,
                JobPostId = application.JobPostId
            };
        }

        public async Task<bool> UpdateApplicationStatusAsync(int applicationId, ApplicationStatus status)
        {
            var app = await _context.JobApplications.FindAsync(applicationId);
            if (app == null) return false;

            app.Status = status;
            app.StatusUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
