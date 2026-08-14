using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobNest.BLL.DTOs;
using JobNest.BLL.Security;
using JobNest.DAL.Data;
using JobNest.DAL.Entities;

namespace JobNest.BLL.Services
{
    public class AccountService : IAccountService
    {
        private readonly JobNestDbContext _context;

        public AccountService(JobNestDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto?> ValidateUserCredentialsAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.Trim().ToLower() && u.IsActive);
            if (user == null) return null;

            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                return null;
            }

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Bio = user.Bio,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<(bool Success, string ErrorMessage, UserDto? User)> RegisterUserAsync(RegisterDto dto)
        {
            var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.Trim().ToLower());
            if (existingUser)
            {
                return (false, "An account with this email address already exists.", null);
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email.Trim().ToLower(),
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                Bio = dto.Bio,
                Role = dto.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userDto = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Bio = user.Bio,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return (true, string.Empty, userDto);
        }

        public async Task<UserProfileDto?> GetUserProfileAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.JobApplications)
                    .ThenInclude(a => a.JobPost)
                    .ThenInclude(j => j!.Company)
                .Include(u => u.OwnedCompanies)
                    .ThenInclude(c => c.JobPosts)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var profile = new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Bio = user.Bio,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                JobApplications = user.JobApplications.Select(a => new JobApplicationDto
                {
                    Id = a.Id,
                    ResumeUrl = a.ResumeUrl,
                    CoverLetter = a.CoverLetter,
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    JobPostId = a.JobPostId,
                    JobTitle = a.JobPost != null ? a.JobPost.Title : string.Empty,
                    CompanyName = a.JobPost != null && a.JobPost.Company != null ? a.JobPost.Company.Name : string.Empty
                }).ToList(),
                OwnedCompanies = user.OwnedCompanies.Select(c => new CompanyDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Industry = c.Industry,
                    Location = c.Location,
                    LogoUrl = c.LogoUrl,
                    ActiveJobCount = c.JobPosts.Count(j => j.IsActive)
                }).ToList(),
                PostedJobs = user.OwnedCompanies.SelectMany(c => c.JobPosts).Select(j => new JobPostDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    Description = j.Description,
                    Location = j.Location,
                    MinSalary = j.MinSalary,
                    MaxSalary = j.MaxSalary,
                    JobType = j.JobType,
                    IsActive = j.IsActive,
                    PostedAt = j.PostedAt
                }).ToList()
            };

            return profile;
        }

        public async Task<bool> UpdateUserProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.FullName = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;
            user.Bio = dto.Bio;
            if (!string.IsNullOrWhiteSpace(dto.ProfilePictureUrl))
            {
                user.ProfilePictureUrl = dto.ProfilePictureUrl;
            }
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
