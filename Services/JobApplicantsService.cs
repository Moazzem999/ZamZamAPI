using ZamZamAPI.Dtos.JobApplicant;
using ZamZamAPI.Repositories.Interfaces;
using ZamZamAPI.Services.Interfaces;
using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Services
{
    public class JobApplicantsService(IJobApplicantsRepository jobApplicantsRepository) : IJobApplicantsService
    {
        private readonly IJobApplicantsRepository jobApplicantsRepository = jobApplicantsRepository;

        public async Task<Result<PagedResult<JobApplicantResponseDto>>> GetAllByJobPostId(JobApplicantSearchDto searchDto)
        {
            return await jobApplicantsRepository.GetAllByJobPostId(searchDto);
        }

        public async Task<Result<long>> Create(JobApplicantRequestDto dto)
        {
            return await jobApplicantsRepository.Create(dto);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            return await jobApplicantsRepository.Delete(id);
        }
    }
}
