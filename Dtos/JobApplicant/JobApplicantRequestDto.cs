using System.ComponentModel.DataAnnotations;

namespace ZamZamAPI.Dtos.JobApplicant
{
    public class JobApplicantRequestDto
    {
        [Required(ErrorMessage = "Job post is required.")]
        public long JobPostId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [MaxLength(150, ErrorMessage = "Full name cannot exceed 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(20, ErrorMessage = "Years of experience cannot exceed 20 characters.")]
        public string YearsOfExperience { get; set; } = string.Empty;

        public decimal? ExpectedSalary { get; set; }

        [MaxLength(255, ErrorMessage = "Portfolio/LinkedIn URL cannot exceed 255 characters.")]
        public string? PortfolioLinkedInUrl { get; set; }

        public IFormFile? Resume { get; set; }
    }
}
