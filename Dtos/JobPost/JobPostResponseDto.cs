using ZamZamAPI.Dtos.Common;
using ZamZamAPI.Shared.Enum;

namespace ZamZamAPI.Dtos.JobPost
{
    public class JobPostResponseDto : BaseDto
    {
        public string JobTitle { get; set; } = string.Empty;
        public Department DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public EmploymentType EmploymentTypeId { get; set; }
        public string EmploymentTypeName { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string Salary { get; set; } = string.Empty;
        public string JobLocation { get; set; } = string.Empty;
        public string RoleOverview { get; set; } = string.Empty;
        public DateTime? ApplicationDeadline { get; set; }
        public string? PosterPath { get; set; }

        public List<JobResponsibilityResponseDto> JobResponsibilities { get; set; } = new();
        public List<JobQualificationResponseDto> JobQualifications { get; set; } = new();
    }
}
