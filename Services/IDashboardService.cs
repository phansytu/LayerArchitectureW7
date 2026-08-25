using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Model.Views;

namespace StudentAPIw6.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDTO> GetSummaryStats();
        Task<PageResponse<DetailReportStudent>> GetDetailReportStudent(DashBoardChiTietRequest request);
        Task<List<StatisticsByClass>> GetDashBoardStatisticsByClass();
    }
}