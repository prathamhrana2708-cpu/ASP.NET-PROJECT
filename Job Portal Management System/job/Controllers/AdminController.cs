using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.JobViewModels;

namespace JobPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/ManageJobs
        [HttpGet]
        public async Task<IActionResult> ManageJobs(string? search, string? status)
        {
            var query = _context.Jobs
                .Include(j => j.Applications)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(j => j.Title.Contains(term) || j.CompanyName.Contains(term) || j.Location.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (status.Equals("active", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(j => j.IsActive);
                }
                else if (status.Equals("closed", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(j => !j.IsActive);
                }
            }

            var jobs = await query
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(jobs);
        }

        // GET: /Admin/CreateJob
        [HttpGet]
        public IActionResult CreateJob()
        {
            var model = new JobFormViewModel
            {
                LastDateToApply = DateTime.Today.AddDays(30),
                IsActive = true
            };
            return View(model);
        }

        // POST: /Admin/CreateJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(JobFormViewModel model)
        {
            if (model.LastDateToApply < DateTime.Today)
            {
                ModelState.AddModelError("LastDateToApply", "The last date to apply cannot be in the past.");
            }

            if (ModelState.IsValid)
            {
                var job = new Job
                {
                    Title = model.Title.Trim(),
                    CompanyName = model.CompanyName.Trim(),
                    Location = model.Location.Trim(),
                    Description = model.Description.Trim(),
                    RequiredSkills = model.RequiredSkills.Trim(),
                    PostedDate = DateTime.Now,
                    LastDateToApply = model.LastDateToApply,
                    IsActive = model.IsActive
                };

                _context.Jobs.Add(job);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Job '{job.Title}' at '{job.CompanyName}' was created successfully!";
                return RedirectToAction(nameof(ManageJobs));
            }

            return View(model);
        }

        // GET: /Admin/EditJob/5
        [HttpGet]
        public async Task<IActionResult> EditJob(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                TempData["ErrorMessage"] = "Job not found.";
                return RedirectToAction(nameof(ManageJobs));
            }

            var model = new JobFormViewModel
            {
                JobId = job.JobId,
                Title = job.Title,
                CompanyName = job.CompanyName,
                Location = job.Location,
                Description = job.Description,
                RequiredSkills = job.RequiredSkills,
                LastDateToApply = job.LastDateToApply,
                IsActive = job.IsActive
            };

            return View(model);
        }

        // POST: /Admin/EditJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, JobFormViewModel model)
        {
            if (id != model.JobId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var job = await _context.Jobs.FindAsync(id);
                if (job == null)
                {
                    TempData["ErrorMessage"] = "Job not found.";
                    return RedirectToAction(nameof(ManageJobs));
                }

                job.Title = model.Title.Trim();
                job.CompanyName = model.CompanyName.Trim();
                job.Location = model.Location.Trim();
                job.Description = model.Description.Trim();
                job.RequiredSkills = model.RequiredSkills.Trim();
                job.LastDateToApply = model.LastDateToApply;
                job.IsActive = model.IsActive;

                _context.Update(job);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Job '{job.Title}' was updated successfully!";
                return RedirectToAction(nameof(ManageJobs));
            }

            return View(model);
        }

        // POST: /Admin/ToggleJobStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleJobStatus(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                TempData["ErrorMessage"] = "Job not found.";
                return RedirectToAction(nameof(ManageJobs));
            }

            job.IsActive = !job.IsActive;
            _context.Update(job);
            await _context.SaveChangesAsync();

            var statusText = job.IsActive ? "Activated" : "Closed";
            TempData["SuccessMessage"] = $"Job '{job.Title}' has been {statusText} successfully!";
            return RedirectToAction(nameof(ManageJobs));
        }

        // POST: /Admin/DeleteJob/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                TempData["ErrorMessage"] = "Job not found.";
                return RedirectToAction(nameof(ManageJobs));
            }

            var title = job.Title;
            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Job '{title}' and all associated applications have been deleted.";
            return RedirectToAction(nameof(ManageJobs));
        }

        // GET: /Admin/ManageApplications
        [HttpGet]
        public async Task<IActionResult> ManageApplications(int? jobId, string? status)
        {
            var query = _context.JobApplications
                .Include(a => a.Job)
                .Include(a => a.ApplicationUser)
                .AsQueryable();

            if (jobId.HasValue && jobId.Value > 0)
            {
                query = query.Where(a => a.JobId == jobId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var applications = await query
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            var jobs = await _context.Jobs.OrderBy(j => j.Title).ToListAsync();

            var model = new AdminApplicationsViewModel
            {
                Applications = applications,
                Jobs = jobs,
                SelectedJobId = jobId,
                SelectedStatus = status
            };

            return View(model);
        }

        // POST: /Admin/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int applicationId, string newStatus, int? filterJobId, string? filterStatus)
        {
            var validStatuses = new[] { "Pending", "Under Review", "Shortlisted", "Rejected", "Selected" };
            if (!validStatuses.Contains(newStatus))
            {
                TempData["ErrorMessage"] = "Invalid status specified.";
                return RedirectToAction(nameof(ManageApplications), new { jobId = filterJobId, status = filterStatus });
            }

            var application = await _context.JobApplications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

            if (application == null)
            {
                TempData["ErrorMessage"] = "Application not found.";
                return RedirectToAction(nameof(ManageApplications), new { jobId = filterJobId, status = filterStatus });
            }

            var oldStatus = application.Status;
            application.Status = newStatus;
            _context.Update(application);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Application for '{application.FullName}' ({application.Job?.Title}) changed from '{oldStatus}' to '{newStatus}'.";
            return RedirectToAction(nameof(ManageApplications), new { jobId = filterJobId, status = filterStatus });
        }
    }
}

