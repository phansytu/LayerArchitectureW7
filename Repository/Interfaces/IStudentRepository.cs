using StudentAPIw6.Model;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;

namespace StudentAPIw6.Repository.Interfaces
{
    public interface IStudentRepository
    {

        Task<(List<Student> Data, int TotalCount)> GetAllAsync(StudentQueryRequest request);
        Task<Student?> GetByIdAsync(int id);
        Task<Student?> GetByMsvAsync(string StudentCode);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(Student student);
        Task<bool> SaveChangesAsync();
        Task<PageResponse<StudentAdvancedDTO>> GetPagedAdvancedAsync(StudentAdvancedRequest request);
    }
}