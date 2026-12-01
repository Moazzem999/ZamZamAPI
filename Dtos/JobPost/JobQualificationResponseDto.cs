using ZamZamAPI.Dtos.Common;

namespace ZamZamAPI.Dtos.JobPost
{
    public class JobQualificationResponseDto : BaseDto
    {
        public long JobPostId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
