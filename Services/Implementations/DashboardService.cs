using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Model.Views;
using StudentAPIw6.Repository.Interfaces;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;

        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        public async Task<DashboardSummaryDTO> GetSummaryStats()
            => await _repository.GetSummaryStatsAsync();

        public async Task<PageResponse<DetailReportStudent>> GetDetailReportStudent(DashBoardChiTietRequest request)
        {
            if (request.PageIndex < 1) request.PageIndex = 1;
            if (request.PageSize < 1) request.PageSize = 10;

            return await _repository.GetDetailReportStudentAsync(request);
        }

        public async Task<List<StatisticsByClass>> GetDashBoardStatisticsByClass()
            => await _repository.GetDashBoardStatisticsByClassAsync();

    }
}