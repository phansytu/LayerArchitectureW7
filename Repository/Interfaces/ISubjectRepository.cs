using StudentAPIw6.Model;
using StudentAPIw6.API.DTOs.Request;

namespace StudentAPIw6.Repository.Interfaces
{
    public interface ISubjectRepository
    {
        Task<(List<Subject> Data, int TotalCount)> GetAllAsync(PaginationRequest request);
        Task<Subject?> GetByIdAsync(int id);
        Task<Subject?> GetByMaSubjectAsync(string maSubject);
        Task<Subject?> GetByTenSubjectAsync(string tenSubject);
        Task AddAsync(Subject Subject);
        Task UpdateAsync(Subject Subject);
        Task DeleteAsync(Subject Subject);
        Task<bool> SaveChangesAsync();
    }
}