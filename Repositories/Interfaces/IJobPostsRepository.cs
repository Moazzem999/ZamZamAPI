using ZamZamAPI.Dtos.JobPost;
using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Repositories.Interfaces
{
    public interface IJobPostsRepository
    {
        Task<Result<PagedResult<JobPostResponseDto>>> GetAll(JobPostSearchDto searchDto);
        Task<Result<List<JobPostResponseDto>>> GetAllForDisplay();
        Task<Result<JobPostResponseDto>> GetById(long id);
        Task<Result<List<JobPostResponseDto>>> GetByName(string name);
        Task<Result<long>> Create(JobPostRequestDto dto);
        Task<Result<JobPostResponseDto>> Update(JobPostRequestDto dto);
        Task<Result<bool>> Delete(long id);
    }
}
