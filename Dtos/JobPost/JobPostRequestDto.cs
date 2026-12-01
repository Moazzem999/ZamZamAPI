using System.ComponentModel.DataAnnotations;
using ZamZamAPI.Shared.Enum;

namespace ZamZamAPI.Dtos.JobPost
{
    public class JobPostRequestDto
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Job title is required.")]
        [MaxLength(150, ErrorMessage = "Job title cannot exceed 150 characters.")]
        public string JobTitle { get; set; } = string.Empty;

        public Department DepartmentId { get; set; }
        public EmploymentType EmploymentTypeId { get; set; }

        [MaxLength(50, ErrorMessage = "Experience cannot exceed 50 characters.")]
        public string Experience { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "Salary cannot exceed 50 characters.")]
        public string Salary { get; set; } = string.Empty;

        [MaxLength(150, ErrorMessage = "Job location cannot exceed 150 characters.")]
        public string JobLocation { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Role overview cannot exceed 500 characters.")]
        public string RoleOverview { get; set; } = string.Empty;

        public DateTime? ApplicationDeadline { get; set; }

        public IFormFile? Poster { get; set; }

        public List<JobResponsibilityRequestDto>? JobResponsibilities { get; set; } = new();
        public string? JobResponsibilitiesJson { get; set; }

        public List<JobQualificationRequestDto>? JobQualifications { get; set; } = new();
        public string? JobQualificationsJson { get; set; }
    }
}
