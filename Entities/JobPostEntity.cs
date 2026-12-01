using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZamZamAPI.Entities.Common;
using ZamZamAPI.Shared.Enum;

namespace ZamZamAPI.Entities
{
    [Table("JobPosts")]
    public class JobPostEntity : BaseEntity
    {
        [MaxLength(150)]
        public string JobTitle { get; set; } = string.Empty;

        public Department DepartmentId { get; set; }
        public EmploymentType EmploymentTypeId { get; set; }

        [MaxLength(50)]
        public string Experience { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string Salary { get; set; } = string.Empty;

        [MaxLength(150)]
        public string JobLocation { get; set; } = string.Empty;

        [MaxLength(500)]
        public string RoleOverview { get; set; } = string.Empty;

        public DateTime? ApplicationDeadline { get; set; }

        [MaxLength(255)]
        public string? PosterPath { get; set; }

        // Navigation Properties
        public ICollection<JobResponsibilityEntity> JobResponsibilities { get; set; } = new List<JobResponsibilityEntity>();
        public ICollection<JobQualificationEntity> JobQualifications { get; set; } = new List<JobQualificationEntity>();
        public ICollection<JobApplicantEntity> JobApplicants { get; set; } = new List<JobApplicantEntity>();
    }
}
