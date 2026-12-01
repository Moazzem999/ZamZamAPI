using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZamZamAPI.Entities.Common;

namespace ZamZamAPI.Entities
{
    [Table("JobApplicants")]
    public class JobApplicantEntity : BaseEntity
    {
        public long JobPostId { get; set; }

        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(20)]
        public string YearsOfExperience { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ExpectedSalary { get; set; }

        [MaxLength(255)]
        public string? PortfolioLinkedInUrl { get; set; }

        [MaxLength(255)]
        public string? ResumePath { get; set; }

        // Navigation Property
        [ForeignKey(nameof(JobPostId))]
        public virtual JobPostEntity JobPost { get; set; } = null!;
    }
}
