using ZamZamAPI.Dtos.JobApplicant;
using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Services.Interfaces
{
    public interface IJobApplicantsService
    {
        Task<Result<PagedResult<JobApplicantResponseDto>>> GetAllByJobPostId(JobApplicantSearchDto searchDto);
        Task<Result<long>> Create(JobApplicantRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
