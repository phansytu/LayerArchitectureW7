using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Model.Views;

namespace StudentAPIw6.Repository.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDTO> GetSummaryStatsAsync();
        Task<PageResponse<DetailReportStudent>> GetDetailReportStudentAsync(DashBoardChiTietRequest request);
        Task<List<StatisticsByClass>> GetDashBoardStatisticsByClassAsync();
    }
}