using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using JobNest.BLL.Services;

namespace JobNest.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        // GET: /Companies
        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllCompaniesAsync();
            return View(companies);
        }

        // GET: /Companies/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }
    }
}
