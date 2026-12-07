using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobPortal.Models
{
    public class Job
    {
        [Key]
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

        [Required(ErrorMessage = "Job description is required.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Required skills are required.")]
        [Display(Name = "Required Skills")]
        public string RequiredSkills { get; set; } = string.Empty;

        [Display(Name = "Posted Date")]
        [DataType(DataType.Date)]
        public DateTime PostedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Last date to apply is required.")]
        [Display(Name = "Last Date to Apply")]
        [DataType(DataType.Date)]
        public DateTime LastDateToApply { get; set; }

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}

