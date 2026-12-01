using ZamZamAPI.Dtos.Common;

namespace ZamZamAPI.Dtos.JobApplicant
{
    public class JobApplicantSearchDto : PaginationDto
    {
        public long JobPostId { get; set; }
        public string? SearchTerm { get; set; }
    }
}
