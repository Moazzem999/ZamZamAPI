using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZamZamAPI.Entities.Common;

namespace ZamZamAPI.Entities
{
    [Table("JobQualifications")]
    public class JobQualificationEntity : BaseEntity
    {
        public long JobPostId { get; set; }

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;

        // Navigation Property
        [ForeignKey(nameof(JobPostId))]
        public virtual JobPostEntity JobPost { get; set; } = null!;
    }
}
