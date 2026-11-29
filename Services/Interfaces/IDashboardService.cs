using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<Result<int>> GetEmployeeCount();
        Task<Result<int>> GetScheduledTaskCount();
    }
}
