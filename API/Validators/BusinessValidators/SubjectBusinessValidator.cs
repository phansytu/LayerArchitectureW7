using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentAPIw6.Context;
using StudentAPIw6.Model;
using static StudentAPIw6.API.Exceptions.SubjectException;

namespace StudentAPIw6.API.Validators.BusinessValidators
{
    public class SubjectBusinessValidator
    {
        private readonly AppDbContext _appDbContext;

        public SubjectBusinessValidator(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<Subject> CheckId(int id)
        {
            var byId = await _appDbContext.Subjects
               .FindAsync(id);
            if (byId == null)
            {
                throw new SubjectNotFoundException($"Bộ môn có Id {id} không tồn tại.");
            }
            return byId;
        }
        public async Task<Subject> CheckMaBM(string mabm)
        {
            var ByMa = await _appDbContext.Subjects
               .FirstOrDefaultAsync(x => x.maBM == mabm);
            if (ByMa == null)
            {
                throw new SubjectNotFoundException(
                    $"Mã bộ môn {mabm} không tồn tại"
                );
            }
            return ByMa;
        }
        public async Task CheckTenSubject(string tenmon)
        {
            var ByTen = await _appDbContext.Subjects
               .AnyAsync(x => x.tenBM == tenmon);
            if (ByTen)
            {
                throw new SubjectBadRequestException(
                    $"Ten bộ môn {tenmon} đã tồn tại"
                );
            }

        }
    }
}