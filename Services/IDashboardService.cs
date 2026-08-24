using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Model.Views;

namespace StudentAPIw6.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDTO> GetSummaryStats();
        Task<PageResponse<BaoCaoChiTietSinhVien>> GetBaoCaoChiTietSinhVien(BaoCaoChiTietRequest request);
        Task<List<ThongKeTheoLop>> GetBaoCaoThongKeTheoLop();
    }
}