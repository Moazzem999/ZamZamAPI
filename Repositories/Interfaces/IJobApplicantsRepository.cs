using ZamZamAPI.Dtos.JobApplicant;
using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Repositories.Interfaces
{
    public interface IJobApplicantsRepository
    {
        Task<Result<PagedResult<JobApplicantResponseDto>>> GetAllByJobPostId(JobApplicantSearchDto searchDto);
        Task<Result<long>> Create(JobApplicantRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
