
using StudentAPIw6.Model;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.response;
namespace StudentAPIw6.Repository.Interfaces
{
    public interface IClassesRepository
    {
        Task<(List<Classes> Data, int TotalCount)> GetAllAsync(PaginationRequest request);
        Task<Classes?> GetByClassCodeAsync(string ClassCode);
        Task<Classes?> GetByClassNameAsync(string ClassName);
        Task AddAsync(Classes Classes);
        Task UpdateAsync(Classes Classes);
        Task DeleteAsync(Classes Classes);
        Task<bool> SaveChangesAsync();

        // Thống kê - join sang Student
        Task<List<ThongKeClasses>> ThongKeClassesAsync();
    }
}