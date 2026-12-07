using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.JobViewModels;

namespace JobPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch latest 6 active jobs where LastDateToApply >= Today
            var latestJobs = await _context.Jobs
                .Where(j => j.IsActive && j.LastDateToApply >= DateTime.Today)
                .OrderByDescending(j => j.PostedDate)
                .Take(6)
                .ToListAsync();

            var totalJobsCount = await _context.Jobs.CountAsync(j => j.IsActive);
            var totalApplicationsCount = await _context.JobApplications.CountAsync();
            var totalCompaniesCount = await _context.Jobs.Select(j => j.CompanyName).Distinct().CountAsync();

            var viewModel = new HomeViewModel
            {
                LatestJobs = latestJobs,
                TotalJobsCount = totalJobsCount,
                TotalApplicationsCount = totalApplicationsCount,
                TotalCompaniesCount = totalCompaniesCount
            };

            return View(viewModel);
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
