using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobNest.BLL.Services;
using JobNest.BLL.DTOs;
using JobNest.DAL.Entities;

namespace JobNest.Controllers
{
    public class JobsController : Controller
    {
        private readonly IJobService _jobService;
        private readonly ICategoryService _categoryService;
        private readonly ICompanyService _companyService;
        private readonly IJobApplicationService _applicationService;

        public JobsController(
            IJobService jobService,
            ICategoryService categoryService,
            ICompanyService companyService,
            IJobApplicationService applicationService)
        {
            _jobService = jobService;
            _categoryService = categoryService;
            _companyService = companyService;
            _applicationService = applicationService;
        }

        // GET: /Jobs
        public async Task<IActionResult> Index(string? search, int? categoryId, JobType? jobType)
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Search = search;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedJobType = jobType;

            var jobs = await _jobService.GetAllJobsAsync(search, categoryId, jobType);
            return View(jobs);
        }

        // GET: /Jobs/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var job = await _jobService.GetJobByIdAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            return View(job);
        }

        // GET: /Jobs/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Companies = await _companyService.GetAllCompaniesAsync();
            return View();
        }

        // POST: /Jobs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJobPostDto dto)
        {
            if (ModelState.IsValid)
            {
                await _jobService.CreateJobAsync(dto);
                TempData["SuccessMessage"] = "Job post created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Companies = await _companyService.GetAllCompaniesAsync();
            return View(dto);
        }

        // POST: /Jobs/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(CreateJobApplicationDto dto)
        {
            if (ModelState.IsValid)
            {
                await _applicationService.ApplyForJobAsync(dto);
                TempData["SuccessMessage"] = "Your application has been submitted successfully!";
                return RedirectToAction(nameof(Details), new { id = dto.JobPostId });
            }

            TempData["ErrorMessage"] = "Failed to submit application. Please check your inputs.";
            return RedirectToAction(nameof(Details), new { id = dto.JobPostId });
        }
    }
}
