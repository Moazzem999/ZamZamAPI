using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZamZamAPI.Entities.Common;

namespace ZamZamAPI.Entities
{
    [Table("JobResponsibilities")]
    public class JobResponsibilityEntity : BaseEntity
    {
        public long JobPostId { get; set; }

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;

        // Navigation Property
        [ForeignKey(nameof(JobPostId))]
        public virtual JobPostEntity JobPost { get; set; } = null!;
    }
}
