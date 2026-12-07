using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace JobPortal.Models.JobViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name must be between 2 and 100 characters.", MinimumLength = 2)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, ErrorMessage = "Password must be at least 6 characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class ApplyJobViewModel
    {
        [Required]
        public int JobId { get; set; }

        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime LastDateToApply { get; set; }
        public string Description { get; set; } = string.Empty;
        public string RequiredSkills { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [RegularExpression(@"^[0-9+\-\s()]{7,20}$", ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please upload your resume.")]
        [Display(Name = "Resume (PDF, DOC, DOCX only - Max 5MB)")]
        public IFormFile? ResumeFile { get; set; }

        public bool HasAlreadyApplied { get; set; }
        public string? ExistingApplicationStatus { get; set; }
        public DateTime? ExistingAppliedDate { get; set; }
    }

    public class JobFormViewModel
    {
        public int JobId { get; set; }

        [Required(ErrorMessage = "Job title is required.")]
        [StringLength(150, ErrorMessage = "Job title cannot exceed 150 characters.")]
        [Display(Name = "Job Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters.")]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required skills are required.")]
        [Display(Name = "Required Skills (e.g. C#, .NET 8, SQL Server, HTML)")]
        public string RequiredSkills { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last date to apply is required.")]
        [Display(Name = "Last Date to Apply")]
        [DataType(DataType.Date)]
        public DateTime LastDateToApply { get; set; } = DateTime.Today.AddDays(30);

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;
    }

    public class HomeViewModel
    {
        public IEnumerable<Job> LatestJobs { get; set; } = new List<Job>();
        public int TotalJobsCount { get; set; }
        public int TotalApplicationsCount { get; set; }
        public int TotalCompaniesCount { get; set; }
        public string? SearchTerm { get; set; }
        public string? Location { get; set; }
    }

    public class JobListingViewModel
    {
        public IEnumerable<Job> Jobs { get; set; } = new List<Job>();
        public string? Search { get; set; }
        public string? Location { get; set; }
        public int TotalActiveJobs { get; set; }
    }

    public class AdminApplicationsViewModel
    {
        public IEnumerable<JobApplication> Applications { get; set; } = new List<JobApplication>();
        public IEnumerable<Job> Jobs { get; set; } = new List<Job>();
        public int? SelectedJobId { get; set; }
        public string? SelectedStatus { get; set; }
    }
}

