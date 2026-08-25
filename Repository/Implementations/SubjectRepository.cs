using Microsoft.EntityFrameworkCore;
using StudentAPIw6.Model;
using StudentAPIw6.Context;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Repository.Interfaces;

namespace StudentAPIw6.Repository.Implementations
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _appDbContext;

        public SubjectRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<(List<Subject> Data, int TotalCount)> GetAllAsync(PaginationRequest request)
        {
            var query = _appDbContext.Subjects.AsQueryable();

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<Subject?> GetByIdAsync(int Id)
            => await _appDbContext.Subjects.FirstOrDefaultAsync(x => x.id == Id);

        public async Task<Subject?> GetByMaSubjectAsync(string maSubject)
            => await _appDbContext.Subjects.FirstOrDefaultAsync(x => x.maBM == maSubject);

        public async Task<Subject?> GetByTenSubjectAsync(string tenSubject)
            => await _appDbContext.Subjects.FirstOrDefaultAsync(x => x.tenBM == tenSubject);

        public async Task AddAsync(Subject Subject)
            => await _appDbContext.Subjects.AddAsync(Subject);

        public Task UpdateAsync(Subject Subject)
        {
            _appDbContext.Subjects.Update(Subject);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Subject Subject)
        {
            _appDbContext.Subjects.Remove(Subject);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
            => await _appDbContext.SaveChangesAsync() > 0;
    }
}