using ZamZamAPI.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace ZamZamAPI.Entities.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options,
    ICurrentUserService currentUserService) : BaseDbContext(options, currentUserService)
    {
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserRoleMappingEntity> UserRoleMappings { get; set; }
        public DbSet<SecurityManuEntity> SecurityManus { get; set; }
        public DbSet<SecurityRolePermissionEntity> SecurityRolePermissions { get; set; }
        public DbSet<BrandImageEntity> BrandImages { get; set; }
        public DbSet<AboutUsEntity> AboutUs { get; set; }
        public DbSet<EmployeeEntity> Employees { get; set; }
        public DbSet<EmployeeTaskEntity> EmployeeTasks { get; set; }
        public DbSet<LocationHistoryEntity> LocationHistories { get; set; }
        public DbSet<QuotationRequestEntity> QuotationRequests { get; set; }
        public DbSet<ServiceEntity> Services { get; set; }
        public DbSet<ServiceHighlightEntity> ServiceHighlights { get; set; }
        public DbSet<MachineryCategoryEntity> MachineryCategories { get; set; }
        public DbSet<MachineryEntity> Machineries { get; set; }
        public DbSet<ProductCategoryEntity> ProductCategories { get; set; }
        public DbSet<ProductEntity> Products { get; set; }
        public DbSet<ContactInquiryEntity> ContactInquiries { get; set; }
        public DbSet<JobPostEntity> JobPosts { get; set; }
        public DbSet<JobResponsibilityEntity> JobResponsibilities { get; set; }
        public DbSet<JobQualificationEntity> JobQualifications { get; set; }
        public DbSet<JobApplicantEntity> JobApplicants { get; set; }
    }
}
