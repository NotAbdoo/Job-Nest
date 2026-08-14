using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobNest.Models;
using JobNest.BLL.Services;

namespace JobNest.Controllers
{
    public class HomeController : Controller
    {
        private readonly IJobService _jobService;
        private readonly ICategoryService _categoryService;
        private readonly ICompanyService _companyService;

        public HomeController(
            IJobService jobService,
            ICategoryService categoryService,
            ICompanyService companyService)
        {
            _jobService = jobService;
            _categoryService = categoryService;
            _companyService = companyService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.FeaturedJobs = await _jobService.GetAllJobsAsync();
            ViewBag.Companies = await _companyService.GetAllCompaniesAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
