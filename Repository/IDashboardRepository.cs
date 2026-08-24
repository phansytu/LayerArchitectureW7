using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Model.Views;

namespace StudentAPIw6.Repository
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDTO> GetSummaryStatsAsync();
        Task<PageResponse<BaoCaoChiTietSinhVien>> GetBaoCaoChiTietSinhVienAsync(BaoCaoChiTietRequest request);
        Task<List<ThongKeTheoLop>> GetBaoCaoThongKeTheoLopAsync();
    }
}