using ZamZamAPI.Repositories.Interfaces;
using ZamZamAPI.Services.Interfaces;
using ZamZamAPI.Shared.Infrastructure;

namespace ZamZamAPI.Services
{
    public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
    {
        private readonly IDashboardRepository dashboardRepository = dashboardRepository;

        public async Task<Result<int>> GetEmployeeCount()
        {
            return await dashboardRepository.GetEmployeeCount();
        }

        public async Task<Result<int>> GetScheduledTaskCount()
        {
            return await dashboardRepository.GetScheduledTaskCount();
        }
    }
}
