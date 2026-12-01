using Microsoft.EntityFrameworkCore;
using ZamZamAPI.Dtos.JobApplicant;
using ZamZamAPI.Entities;
using ZamZamAPI.Entities.Context;
using ZamZamAPI.Repositories.Interfaces;
using ZamZamAPI.Shared.Enum;
using ZamZamAPI.Shared.Infrastructure;
using ZamZamAPI.Shared.Utilities;

namespace ZamZamAPI.Repositories
{
    public class JobApplicantsRepository(
        AppDbContext context,
        IWebHostEnvironment environment) : IJobApplicantsRepository
    {
        private readonly AppDbContext context = context;
        private readonly IWebHostEnvironment environment = environment;

        public async Task<Result<PagedResult<JobApplicantResponseDto>>> GetAllByJobPostId(JobApplicantSearchDto searchDto)
        {
            if (searchDto.JobPostId <= 0)
            {
                return await Result<PagedResult<JobApplicantResponseDto>>.BadRequestAsync("Valid JobPostId is required.");
            }

            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = context.JobApplicants
                .AsNoTracking()
                .Include(x => x.JobPost)
                .Where(x => x.Status == Status.Active && x.JobPostId == searchDto.JobPostId);

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    x.FullName.Contains(searchTerm) ||
                    x.Email.Contains(searchTerm) ||
                    x.PhoneNumber.Contains(searchTerm) ||
                    x.YearsOfExperience.Contains(searchTerm)
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtoList = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<JobApplicantResponseDto>(dtoList, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<JobApplicantResponseDto>>.SuccessAsync("Job applicants retrieved successfully.", pagedResult);
        }

        public async Task<Result<long>> Create(JobApplicantRequestDto dto)
        {
            var validationError = ValidateRequest(dto);
            if (validationError != null)
            {
                return await Result<long>.BadRequestAsync(validationError);
            }

            var jobPostExists = await context.JobPosts
                .AsNoTracking()
                .AnyAsync(x => x.Id == dto.JobPostId && x.Status == Status.Active);

            if (!jobPostExists)
            {
                return await Result<long>.RecordNotFoundAsync("Job post not found.");
            }

            string? resumePath = null;
            if (dto.Resume != null && dto.Resume.Length > 0)
            {
                var resumeError = ValidateResume(dto.Resume);
                if (resumeError != null)
                {
                    return await Result<long>.BadRequestAsync(resumeError);
                }

                resumePath = await Helper.SaveImage(environment.ContentRootPath, dto.Resume, "JobApplicants");
            }

            var applicant = new JobApplicantEntity
            {
                JobPostId = dto.JobPostId,
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                YearsOfExperience = dto.YearsOfExperience?.Trim() ?? string.Empty,
                ExpectedSalary = dto.ExpectedSalary,
                PortfolioLinkedInUrl = string.IsNullOrWhiteSpace(dto.PortfolioLinkedInUrl) ? null : dto.PortfolioLinkedInUrl.Trim(),
                ResumePath = resumePath,
                Status = Status.Active
            };

            context.JobApplicants.Add(applicant);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("Application submitted successfully.", applicant.Id);
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.JobApplicants
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("Job applicant not found.");
            }

            if (!string.IsNullOrEmpty(entity.ResumePath))
            {
                Helper.DeleteImage(environment.ContentRootPath, entity.ResumePath);
            }

            entity.ResumePath = null;
            entity.Status = Status.Deleted;

            context.JobApplicants.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Job applicant successfully deleted.", true);
        }

        private static string? ValidateRequest(JobApplicantRequestDto? dto)
        {
            if (dto == null || dto.JobPostId <= 0)
            {
                return "Invalid request data.";
            }

            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                return "Full name is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.Email) || !Helper.IsValidEmail(dto.Email.Trim()))
            {
                return "A valid email is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                return "Phone number is required.";
            }

            if (dto.ExpectedSalary.HasValue && dto.ExpectedSalary.Value < 0)
            {
                return "Expected salary cannot be negative.";
            }

            if (dto.Resume == null || dto.Resume.Length <= 0)
            {
                return "Resume is required.";
            }

            return null;
        }

        private static string? ValidateResume(IFormFile resume)
        {
            const int maxFileSize = 1 * 1024 * 1024; // 1 MB
            string[] allowedFileTypes = [".pdf", ".doc", ".docx"];

            var fileType = Path.GetExtension(resume.FileName).ToLower();

            if (resume.Length > maxFileSize)
            {
                return "Resume size must be less than 1 MB.";
            }

            if (string.IsNullOrEmpty(fileType) || !allowedFileTypes.Contains(fileType))
            {
                return "Invalid file type. Allowed types: .pdf, .doc, .docx";
            }

            return null;
        }

        private static JobApplicantResponseDto MapToDto(JobApplicantEntity x)
        {
            return new JobApplicantResponseDto
            {
                Id = x.Id,
                JobPostId = x.JobPostId,
                JobTitle = x.JobPost?.JobTitle ?? string.Empty,
                FullName = x.FullName,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                YearsOfExperience = x.YearsOfExperience,
                ExpectedSalary = x.ExpectedSalary,
                PortfolioLinkedInUrl = x.PortfolioLinkedInUrl,
                ResumePath = x.ResumePath,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status
            };
        }
    }
}
