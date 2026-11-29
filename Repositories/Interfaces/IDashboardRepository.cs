using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<Result<int>> GetEmployeeCount();
        Task<Result<int>> GetScheduledTaskCount();
    }
}
