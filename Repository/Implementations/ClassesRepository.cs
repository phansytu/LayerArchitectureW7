using Microsoft.EntityFrameworkCore;
using StudentAPIw6.Model;
using StudentAPIw6.Context;
using StudentAPIw6.API.DTOs.response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Repository.Interfaces;

namespace StudentAPIw6.Repository.Implementations
{
    public class ClassesRepository : IClassesRepository
    {
        private readonly AppDbContext _appDbContext;

        public ClassesRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<(List<Classes> Data, int TotalCount)> GetAllAsync(PaginationRequest request)
        {
            var query = _appDbContext.Classess.AsQueryable();

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<Classes?> GetByClassCodeAsync(string ClassCode)
            => await _appDbContext.Classess.FirstOrDefaultAsync(x => x.ClassCode == ClassCode);

        public async Task<Classes?> GetByClassNameAsync(string ClassName)
            => await _appDbContext.Classess.FirstOrDefaultAsync(x => x.ClassName == ClassName);

        public async Task AddAsync(Classes Classes)
            => await _appDbContext.Classess.AddAsync(Classes);

        public Task UpdateAsync(Classes Classes)
        {
            _appDbContext.Classess.Update(Classes);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Classes Classes)
        {
            _appDbContext.Classess.Remove(Classes);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
            => await _appDbContext.SaveChangesAsync() > 0;

        public async Task<List<ThongKeClasses>> ThongKeClassesAsync()
        {
            var query =
                from sv in _appDbContext.Students

                join lp in _appDbContext.Classess on sv.ClassesId equals lp.Id
                // join bm in _appDbContext.Subjects on lp.SubjectId equals bm.Id
                // group sv by sv.ClassesId into g
                group new { sv, lp } by new { lp.Id, lp.ClassName, lp.ChuyenNganh } into g
                select new ThongKeClasses
                {
                    ClassesId = g.Key.Id,
                    ClassName = g.Key.ClassName,
                    ChuyenNganh = g.Key.ChuyenNganh,
                    // TenSubject = bm.TenSubject,
                    SoLuongStudent = g.Count(),
                    DiemTrungBinh = g.Average(x => x.sv.DiemTB),
                    DiemCaoNhat = g.Max(x => x.sv.DiemTB),
                    DiemThapNhat = g.Min(x => x.sv.DiemTB)
                };

            return await query.ToListAsync();
        }
    }
}