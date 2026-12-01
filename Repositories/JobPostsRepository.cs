using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using ZamZamAPI.Dtos.JobPost;
using ZamZamAPI.Entities;
using ZamZamAPI.Entities.Context;
using ZamZamAPI.Repositories.Interfaces;
using ZamZamAPI.Shared.Enum;
using ZamZamAPI.Shared.Infrastructure;
using ZamZamAPI.Shared.Utilities;

namespace ZamZamAPI.Repositories
{
    public class JobPostsRepository(
        AppDbContext context,
        IWebHostEnvironment environment,
        IHttpContextAccessor httpContextAccessor) : IJobPostsRepository
    {
        private readonly AppDbContext context = context;
        private readonly IWebHostEnvironment environment = environment;
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

        public async Task<Result<PagedResult<JobPostResponseDto>>> GetAll(JobPostSearchDto searchDto)
        {
            var pageNumber = searchDto.PageNumber < 1 ? 1 : searchDto.PageNumber;
            var pageSize = searchDto.PageSize < 1 ? 10 : searchDto.PageSize;

            var query = BaseActiveQuery();

            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.Trim();
                query = query.Where(x =>
                    x.JobTitle.Contains(searchTerm) ||
                    x.JobLocation.Contains(searchTerm) ||
                    x.RoleOverview.Contains(searchTerm) ||
                    x.Experience.Contains(searchTerm) ||
                    x.Salary.Contains(searchTerm)
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtoList = data.Select(MapToDto).ToList();
            var pagedResult = new PagedResult<JobPostResponseDto>(dtoList, totalCount, pageNumber, pageSize);

            return await Result<PagedResult<JobPostResponseDto>>.SuccessAsync("Job posts retrieved successfully.", pagedResult);
        }

        public async Task<Result<List<JobPostResponseDto>>> GetAllForDisplay()
        {
            var data = await BaseActiveQuery()
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var dtoList = data.Select(MapToDto).ToList();
            return await Result<List<JobPostResponseDto>>.SuccessAsync("Job posts retrieved successfully.", dtoList);
        }

        public async Task<Result<JobPostResponseDto>> GetById(long id)
        {
            var entity = await BaseActiveQuery()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
            {
                return await Result<JobPostResponseDto>.RecordNotFoundAsync("Job post not found.");
            }

            return await Result<JobPostResponseDto>.SuccessAsync("Job post retrieved successfully.", MapToDto(entity));
        }

        public async Task<Result<List<JobPostResponseDto>>> GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return await Result<List<JobPostResponseDto>>.SuccessAsync("Job posts retrieved successfully.", new List<JobPostResponseDto>());
            }

            var searchTerm = name.Trim();
            var data = await BaseActiveQuery()
                .Where(x => x.JobTitle.Contains(searchTerm))
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var dtoList = data.Select(MapToDto).ToList();
            return await Result<List<JobPostResponseDto>>.SuccessAsync("Job posts retrieved successfully.", dtoList);
        }

        public async Task<Result<long>> Create(JobPostRequestDto dto)
        {
            var validationError = ValidateRequest(dto, isUpdate: false);
            if (validationError != null)
            {
                return await Result<long>.BadRequestAsync(validationError);
            }

            string? posterPath = null;
            if (dto.Poster != null && dto.Poster.Length > 0)
            {
                var imageError = ValidatePoster(dto.Poster);
                if (imageError != null)
                {
                    return await Result<long>.BadRequestAsync(imageError);
                }

                posterPath = await Helper.SaveImage(environment.ContentRootPath, dto.Poster, "JobPosts");
            }

            var jobPost = new JobPostEntity
            {
                JobTitle = dto.JobTitle.Trim(),
                DepartmentId = dto.DepartmentId,
                EmploymentTypeId = dto.EmploymentTypeId,
                Experience = dto.Experience?.Trim() ?? string.Empty,
                Salary = dto.Salary?.Trim() ?? string.Empty,
                JobLocation = dto.JobLocation?.Trim() ?? string.Empty,
                RoleOverview = dto.RoleOverview?.Trim() ?? string.Empty,
                ApplicationDeadline = dto.ApplicationDeadline,
                PosterPath = posterPath,
                Status = Status.Active
            };

            dto.JobResponsibilities = PopulateListFromForm(dto.JobResponsibilities, dto.JobResponsibilitiesJson, "JobResponsibilities", x => !string.IsNullOrWhiteSpace(x.Description));
            dto.JobQualifications = PopulateListFromForm(dto.JobQualifications, dto.JobQualificationsJson, "JobQualifications", x => !string.IsNullOrWhiteSpace(x.Description));

            foreach (var item in dto.JobResponsibilities.Where(r => !string.IsNullOrWhiteSpace(r.Description)))
            {
                jobPost.JobResponsibilities.Add(new JobResponsibilityEntity
                {
                    Description = item.Description.Trim(),
                    DisplayOrder = item.DisplayOrder,
                    Status = Status.Active
                });
            }

            foreach (var item in dto.JobQualifications.Where(q => !string.IsNullOrWhiteSpace(q.Description)))
            {
                jobPost.JobQualifications.Add(new JobQualificationEntity
                {
                    Description = item.Description.Trim(),
                    DisplayOrder = item.DisplayOrder,
                    Status = Status.Active
                });
            }

            context.JobPosts.Add(jobPost);
            await context.SaveChangesAsync();

            return await Result<long>.SuccessAsync("Job post successfully created.", jobPost.Id);
        }

        public async Task<Result<JobPostResponseDto>> Update(JobPostRequestDto dto)
        {
            var validationError = ValidateRequest(dto, isUpdate: true);
            if (validationError != null)
            {
                return await Result<JobPostResponseDto>.BadRequestAsync(validationError);
            }

            var jobPost = await context.JobPosts
                .Include(x => x.JobResponsibilities)
                .Include(x => x.JobQualifications)
                .FirstOrDefaultAsync(x => x.Id == dto.Id && x.Status == Status.Active);

            if (jobPost == null)
            {
                return await Result<JobPostResponseDto>.RecordNotFoundAsync("Job post not found.");
            }

            if (dto.Poster != null && dto.Poster.Length > 0)
            {
                var imageError = ValidatePoster(dto.Poster);
                if (imageError != null)
                {
                    return await Result<JobPostResponseDto>.BadRequestAsync(imageError);
                }

                if (!string.IsNullOrEmpty(jobPost.PosterPath))
                {
                    Helper.DeleteImage(environment.ContentRootPath, jobPost.PosterPath);
                }

                jobPost.PosterPath = await Helper.SaveImage(environment.ContentRootPath, dto.Poster, "JobPosts");
            }

            jobPost.JobTitle = dto.JobTitle.Trim();
            jobPost.DepartmentId = dto.DepartmentId;
            jobPost.EmploymentTypeId = dto.EmploymentTypeId;
            jobPost.Experience = dto.Experience?.Trim() ?? string.Empty;
            jobPost.Salary = dto.Salary?.Trim() ?? string.Empty;
            jobPost.JobLocation = dto.JobLocation?.Trim() ?? string.Empty;
            jobPost.RoleOverview = dto.RoleOverview?.Trim() ?? string.Empty;
            jobPost.ApplicationDeadline = dto.ApplicationDeadline;

            dto.JobResponsibilities = PopulateListFromForm(dto.JobResponsibilities, dto.JobResponsibilitiesJson, "JobResponsibilities", x => !string.IsNullOrWhiteSpace(x.Description));
            dto.JobQualifications = PopulateListFromForm(dto.JobQualifications, dto.JobQualificationsJson, "JobQualifications", x => !string.IsNullOrWhiteSpace(x.Description));

            SyncResponsibilities(jobPost, dto.JobResponsibilities);
            SyncQualifications(jobPost, dto.JobQualifications);

            context.JobPosts.Update(jobPost);
            await context.SaveChangesAsync();

            return await Result<JobPostResponseDto>.SuccessAsync("Job post successfully updated.", MapToDto(jobPost));
        }

        public async Task<Result<bool>> Delete(long id)
        {
            var entity = await context.JobPosts
                .Include(x => x.JobResponsibilities)
                .Include(x => x.JobQualifications)
                .FirstOrDefaultAsync(x => x.Id == id && x.Status == Status.Active);

            if (entity == null)
            {
                return await Result<bool>.RecordNotFoundAsync("Job post not found.");
            }

            if (!string.IsNullOrEmpty(entity.PosterPath))
            {
                Helper.DeleteImage(environment.ContentRootPath, entity.PosterPath);
            }

            entity.PosterPath = null;
            entity.Status = Status.Deleted;

            foreach (var r in entity.JobResponsibilities.Where(x => x.Status == Status.Active))
            {
                r.Status = Status.Deleted;
            }

            foreach (var q in entity.JobQualifications.Where(x => x.Status == Status.Active))
            {
                q.Status = Status.Deleted;
            }

            context.JobPosts.Update(entity);
            await context.SaveChangesAsync();

            return await Result<bool>.SuccessAsync("Job post successfully deleted.", true);
        }

        private IQueryable<JobPostEntity> BaseActiveQuery()
        {
            return context.JobPosts
                .AsNoTracking()
                .Include(x => x.JobResponsibilities)
                .Include(x => x.JobQualifications)
                .Where(x => x.Status == Status.Active);
        }

        private static string? ValidateRequest(JobPostRequestDto? dto, bool isUpdate)
        {
            if (dto == null || (isUpdate && dto.Id <= 0))
            {
                return "Invalid request data.";
            }

            if (string.IsNullOrWhiteSpace(dto.JobTitle))
            {
                return "Job title is required.";
            }

            if (!Enum.IsDefined(typeof(Department), dto.DepartmentId))
            {
                return "Invalid department.";
            }

            if (!Enum.IsDefined(typeof(EmploymentType), dto.EmploymentTypeId))
            {
                return "Invalid employment type.";
            }

            return null;
        }

        private static string? ValidatePoster(IFormFile poster)
        {
            const int maxFileSize = 300 * 1024; // 300 KB
            string[] allowedFileTypes = [".jpg", ".jpeg", ".png"];

            var fileType = Path.GetExtension(poster.FileName).ToLower();

            if (poster.Length > maxFileSize)
            {
                return "Image size must be less than 300 KB.";
            }

            if (string.IsNullOrEmpty(fileType) || !allowedFileTypes.Contains(fileType))
            {
                return "Invalid file type. Allowed types: .jpg, .jpeg, .png";
            }

            return null;
        }

        private List<T> PopulateListFromForm<T>(List<T>? items, string? jsonFallback, string formFieldName, Func<T, bool> isValid)
        {
            if (items != null && items.Any(isValid))
            {
                return items;
            }

            var result = new List<T>();
            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            if (!string.IsNullOrWhiteSpace(jsonFallback))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<List<T>>(jsonFallback, jsonOptions);
                    if (parsed != null && parsed.Count > 0)
                    {
                        result.AddRange(parsed);
                        return result;
                    }
                }
                catch { }
            }

            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext != null && httpContext.Request.HasFormContentType)
            {
                var form = httpContext.Request.Form;
                var formKey = form.Keys.FirstOrDefault(k => string.Equals(k, formFieldName, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(formKey))
                {
                    foreach (var rawVal in form[formKey])
                    {
                        if (string.IsNullOrWhiteSpace(rawVal)) continue;

                        var trimmed = rawVal.Trim();
                        if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
                        {
                            try
                            {
                                var parsedList = JsonSerializer.Deserialize<List<T>>(trimmed, jsonOptions);
                                if (parsedList != null) result.AddRange(parsedList);
                            }
                            catch { }
                        }
                        else if (trimmed.StartsWith('{') && trimmed.EndsWith('}'))
                        {
                            try
                            {
                                var parsedItem = JsonSerializer.Deserialize<T>(trimmed, jsonOptions);
                                if (parsedItem != null) result.Add(parsedItem);
                            }
                            catch { }
                        }
                    }
                }
            }

            return result;
        }

        private static void SyncResponsibilities(JobPostEntity jobPost, List<JobResponsibilityRequestDto> incoming)
        {
            var validIncoming = incoming.Where(x => !string.IsNullOrWhiteSpace(x.Description)).ToList();
            var incomingIds = validIncoming.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();

            foreach (var existing in jobPost.JobResponsibilities.Where(x => x.Status == Status.Active))
            {
                if (!incomingIds.Contains(existing.Id))
                {
                    existing.Status = Status.Deleted;
                }
            }

            foreach (var item in validIncoming)
            {
                var existing = item.Id > 0
                    ? jobPost.JobResponsibilities.FirstOrDefault(x => x.Id == item.Id)
                    : null;

                if (existing != null)
                {
                    existing.Description = item.Description.Trim();
                    existing.DisplayOrder = item.DisplayOrder;
                    existing.Status = Status.Active;
                }
                else
                {
                    jobPost.JobResponsibilities.Add(new JobResponsibilityEntity
                    {
                        JobPostId = jobPost.Id,
                        Description = item.Description.Trim(),
                        DisplayOrder = item.DisplayOrder,
                        Status = Status.Active
                    });
                }
            }
        }

        private static void SyncQualifications(JobPostEntity jobPost, List<JobQualificationRequestDto> incoming)
        {
            var validIncoming = incoming.Where(x => !string.IsNullOrWhiteSpace(x.Description)).ToList();
            var incomingIds = validIncoming.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();

            foreach (var existing in jobPost.JobQualifications.Where(x => x.Status == Status.Active))
            {
                if (!incomingIds.Contains(existing.Id))
                {
                    existing.Status = Status.Deleted;
                }
            }

            foreach (var item in validIncoming)
            {
                var existing = item.Id > 0
                    ? jobPost.JobQualifications.FirstOrDefault(x => x.Id == item.Id)
                    : null;

                if (existing != null)
                {
                    existing.Description = item.Description.Trim();
                    existing.DisplayOrder = item.DisplayOrder;
                    existing.Status = Status.Active;
                }
                else
                {
                    jobPost.JobQualifications.Add(new JobQualificationEntity
                    {
                        JobPostId = jobPost.Id,
                        Description = item.Description.Trim(),
                        DisplayOrder = item.DisplayOrder,
                        Status = Status.Active
                    });
                }
            }
        }

        private static JobPostResponseDto MapToDto(JobPostEntity x)
        {
            return new JobPostResponseDto
            {
                Id = x.Id,
                JobTitle = x.JobTitle,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.DepartmentId.GetEnumDescription(),
                EmploymentTypeId = x.EmploymentTypeId,
                EmploymentTypeName = x.EmploymentTypeId.GetEnumDescription(),
                Experience = x.Experience,
                Salary = x.Salary,
                JobLocation = x.JobLocation,
                RoleOverview = x.RoleOverview,
                ApplicationDeadline = x.ApplicationDeadline,
                PosterPath = x.PosterPath,
                CreatedOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn,
                CreatedBy = x.CreatedBy,
                UpdatedBy = x.UpdatedBy,
                Status = x.Status,
                JobResponsibilities = x.JobResponsibilities != null
                    ? x.JobResponsibilities
                        .Where(r => r.Status == Status.Active)
                        .OrderBy(r => r.DisplayOrder)
                        .ThenBy(r => r.Id)
                        .Select(r => new JobResponsibilityResponseDto
                        {
                            Id = r.Id,
                            JobPostId = r.JobPostId,
                            Description = r.Description,
                            DisplayOrder = r.DisplayOrder,
                            CreatedOn = r.CreatedOn,
                            UpdatedOn = r.UpdatedOn,
                            CreatedBy = r.CreatedBy,
                            UpdatedBy = r.UpdatedBy,
                            Status = r.Status
                        })
                        .ToList()
                    : new List<JobResponsibilityResponseDto>(),
                JobQualifications = x.JobQualifications != null
                    ? x.JobQualifications
                        .Where(q => q.Status == Status.Active)
                        .OrderBy(q => q.DisplayOrder)
                        .ThenBy(q => q.Id)
                        .Select(q => new JobQualificationResponseDto
                        {
                            Id = q.Id,
                            JobPostId = q.JobPostId,
                            Description = q.Description,
                            DisplayOrder = q.DisplayOrder,
                            CreatedOn = q.CreatedOn,
                            UpdatedOn = q.UpdatedOn,
                            CreatedBy = q.CreatedBy,
                            UpdatedBy = q.UpdatedBy,
                            Status = q.Status
                        })
                        .ToList()
                    : new List<JobQualificationResponseDto>()
            };
        }
    }
}
