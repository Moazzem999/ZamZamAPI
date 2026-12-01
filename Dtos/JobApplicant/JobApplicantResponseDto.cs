using ZamZamAPI.Dtos.Common;

namespace ZamZamAPI.Dtos.JobApplicant
{
    public class JobApplicantResponseDto : BaseDto
    {
        public long JobPostId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string YearsOfExperience { get; set; } = string.Empty;
        public decimal? ExpectedSalary { get; set; }
        public string? PortfolioLinkedInUrl { get; set; }
        public string? ResumePath { get; set; }
    }
}
