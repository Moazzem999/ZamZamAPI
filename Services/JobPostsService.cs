using ZamZamAPI.Dtos.JobPost;
using ZamZamAPI.Repositories.Interfaces;
using ZamZamAPI.Services.Interfaces;
using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Services
{
    public class JobPostsService(IJobPostsRepository jobPostsRepository) : IJobPostsService
    {
        private readonly IJobPostsRepository jobPostsRepository = jobPostsRepository;

        public async Task<Result<PagedResult<JobPostResponseDto>>> GetAll(JobPostSearchDto searchDto)
        {
            return await jobPostsRepository.GetAll(searchDto);
        }

        public async Task<Result<List<JobPostResponseDto>>> GetAllForDisplay()
        {
            return await jobPostsRepository.GetAllForDisplay();
        }

        public async Task<Result<JobPostResponseDto>> GetById(long id)
        {
            return await jobPostsRepository.GetById(id);
        }

        public async Task<Result<List<JobPostResponseDto>>> GetByName(string name)
        {
            return await jobPostsRepository.GetByName(name);
        }

        public async Task<Result<long>> Create(JobPostRequestDto dto)
        {
            return await jobPostsRepository.Create(dto);
        }

        public async Task<Result<JobPostResponseDto>> Update(JobPostRequestDto dto)
        {
            return await jobPostsRepository.Update(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await jobPostsRepository.Delete(id);
        }
    }
}
