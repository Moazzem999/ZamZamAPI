using ZamZamAPI.Dtos.Common;
using ZamZamAPI.Shared.Enum;

namespace ZamZamAPI.Dtos.JobPost
{
    public class JobPostSearchDto : PaginationDto
    {
        public string? SearchTerm { get; set; }
    }
}
