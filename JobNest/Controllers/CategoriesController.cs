using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobNest.BLL.Services;

namespace JobNest.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IJobService _jobService;

        public CategoriesController(ICategoryService categoryService, IJobService jobService)
        {
            _categoryService = categoryService;
            _jobService = jobService;
        }

        // GET: /Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        // GET: /Categories/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            ViewBag.Jobs = await _jobService.GetAllJobsAsync(categoryId: id);
            return View(category);
        }
    }
}
