using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobNest.BLL.Services;
using JobNest.DAL.Entities;

namespace JobNest.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly IJobApplicationService _applicationService;

        public ApplicationsController(IJobApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        // GET: /Applications (defaults to seeker #3 for demo)
        public async Task<IActionResult> Index(int seekerId = 3)
        {
            var applications = await _applicationService.GetApplicationsBySeekerIdAsync(seekerId);
            return View(applications);
        }

        // POST: /Applications/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ApplicationStatus status, int jobPostId)
        {
            await _applicationService.UpdateApplicationStatusAsync(id, status);
            TempData["SuccessMessage"] = "Application status updated successfully!";
            return RedirectToAction("Details", "Jobs", new { id = jobPostId });
        }
    }
}
