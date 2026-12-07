using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.JobViewModels;

namespace JobPortal.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public JobsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        // GET: /Jobs
        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? location)
        {
            var query = _context.Jobs
                .Where(j => j.IsActive && j.LastDateToApply >= DateTime.Today);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(j => j.Title.Contains(term) || j.CompanyName.Contains(term) || j.RequiredSkills.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                var loc = location.Trim();
                query = query.Where(j => j.Location.Contains(loc));
            }

            var jobs = await query
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            var viewModel = new JobListingViewModel
            {
                Jobs = jobs,
                Search = search,
                Location = location,
                TotalActiveJobs = jobs.Count
            };

            return View(viewModel);
        }

        // GET: /Jobs/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(m => m.JobId == id);

            if (job == null)
            {
                TempData["ErrorMessage"] = "The requested job was not found.";
                return RedirectToAction(nameof(Index));
            }

            var applyViewModel = new ApplyJobViewModel
            {
                JobId = job.JobId,
                JobTitle = job.Title,
                CompanyName = job.CompanyName,
                Location = job.Location,
                LastDateToApply = job.LastDateToApply,
                Description = job.Description,
                RequiredSkills = job.RequiredSkills
            };

            // If user is logged in, check if they have already applied and pre-fill details
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    applyViewModel.FullName = user.FullName;
                    applyViewModel.Email = user.Email ?? string.Empty;
                    applyViewModel.Phone = user.PhoneNumber ?? string.Empty;

                    var existingApp = await _context.JobApplications
                        .FirstOrDefaultAsync(a => a.JobId == job.JobId && a.UserId == user.Id);

                    if (existingApp != null)
                    {
                        applyViewModel.HasAlreadyApplied = true;
                        applyViewModel.ExistingApplicationStatus = existingApp.Status;
                        applyViewModel.ExistingAppliedDate = existingApp.AppliedDate;
                    }
                }
            }

            return View(applyViewModel);
        }

        // GET: /Jobs/Apply/5
        [HttpGet]
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> Apply(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                TempData["ErrorMessage"] = "Job posting not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!job.IsActive || job.LastDateToApply < DateTime.Today)
            {
                TempData["ErrorMessage"] = "This job posting is closed or the deadline to apply has passed.";
                return RedirectToAction(nameof(Details), new { id = job.JobId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            // Check if already applied
            var existingApplication = await _context.JobApplications
                .FirstOrDefaultAsync(a => a.JobId == job.JobId && a.UserId == user.Id);

            if (existingApplication != null)
            {
                TempData["WarningMessage"] = $"You have already applied for '{job.Title}' on {existingApplication.AppliedDate:MMM dd, yyyy}. Status: {existingApplication.Status}.";
                return RedirectToAction(nameof(Details), new { id = job.JobId });
            }

            var model = new ApplyJobViewModel
            {
                JobId = job.JobId,
                JobTitle = job.Title,
                CompanyName = job.CompanyName,
                Location = job.Location,
                LastDateToApply = job.LastDateToApply,
                Description = job.Description,
                RequiredSkills = job.RequiredSkills,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber ?? string.Empty
            };

            return View(model);
        }

        // POST: /Jobs/Apply
        [HttpPost]
        [Authorize(Roles = "JobSeeker")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplyJobViewModel model)
        {
            var job = await _context.Jobs.FindAsync(model.JobId);
            if (job == null)
            {
                TempData["ErrorMessage"] = "Job posting was not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!job.IsActive || job.LastDateToApply < DateTime.Today)
            {
                TempData["ErrorMessage"] = "This job posting is closed or deadline has passed.";
                return RedirectToAction(nameof(Details), new { id = job.JobId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            // Check for duplicate application
            var existingApplication = await _context.JobApplications
                .FirstOrDefaultAsync(a => a.JobId == job.JobId && a.UserId == user.Id);

            if (existingApplication != null)
            {
                TempData["WarningMessage"] = $"You have already applied for this job on {existingApplication.AppliedDate:MMM dd, yyyy}.";
                return RedirectToAction(nameof(Details), new { id = job.JobId });
            }

            // Validate Resume file
            if (model.ResumeFile == null || model.ResumeFile.Length == 0)
            {
                ModelState.AddModelError("ResumeFile", "Please upload your resume.");
            }
            else
            {
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                var extension = Path.GetExtension(model.ResumeFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ResumeFile", "Only PDF, DOC, and DOCX file formats are allowed.");
                }

                if (model.ResumeFile.Length > 5 * 1024 * 1024) // 5 MB limit
                {
                    ModelState.AddModelError("ResumeFile", "Resume file size must not exceed 5 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                model.JobTitle = job.Title;
                model.CompanyName = job.CompanyName;
                model.Location = job.Location;
                model.LastDateToApply = job.LastDateToApply;
                model.Description = job.Description;
                model.RequiredSkills = job.RequiredSkills;
                return View(model);
            }

            // Save Resume File
            string? resumeRelativePath = null;
            try
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "Resumes");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var extension = Path.GetExtension(model.ResumeFile!.FileName).ToLowerInvariant();
                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileNameWithoutExtension(model.ResumeFile.FileName)}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ResumeFile.CopyToAsync(fileStream);
                }

                resumeRelativePath = $"/Resumes/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"File upload failed: {ex.Message}");
                model.JobTitle = job.Title;
                model.CompanyName = job.CompanyName;
                model.Location = job.Location;
                model.LastDateToApply = job.LastDateToApply;
                model.Description = job.Description;
                model.RequiredSkills = job.RequiredSkills;
                return View(model);
            }

            // Create JobApplication entity
            var application = new JobApplication
            {
                JobId = job.JobId,
                UserId = user.Id,
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                ResumeFilePath = resumeRelativePath,
                AppliedDate = DateTime.Now,
                Status = "Pending"
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Your application for '{job.Title}' at '{job.CompanyName}' has been submitted successfully!";
            return RedirectToAction("MyApplications", "Applications");
        }
    }
}

