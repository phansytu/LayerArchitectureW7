using System.Linq;
using StudentAPIw6.Model;
using static StudentAPIw6.API.Exceptions.ClassesException;
using FluentValidation;
using StudentAPIw6.Context;
using Microsoft.EntityFrameworkCore;
namespace StudentAPIw6.API.Validators.BusinessValidators
{
    public class ClassesBusinessValidator
    {
        private readonly AppDbContext _appDbContext;

        public ClassesBusinessValidator(
            AppDbContext appDbContext
            )
        {
            _appDbContext = appDbContext;
        }

        public async Task<Classes> CheckIdClassCode(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Mã hoặc Id lớp học không được để trống.");
            }
            if (int.TryParse(key, out int id))
            {
                var byId = await _appDbContext.Classess
                .FindAsync(id);
                if (byId == null)
                {
                    throw new ClassesNotFoundException($"Lớp học có Id {id} không tồn tại.");
                }
                return byId;
            }
            var ByMa = await _appDbContext.Classess
                .FirstOrDefaultAsync(x => x.ClassCode == key);
            if (ByMa == null)
            {
                throw new ClassesNotFoundException(
                    $"Lớp {key} không tồn tại"
                );
            }
            return ByMa;
        }


        public async Task CheckClassName(string ClassName)
        {
            var exists = await _appDbContext.Classess
                .AnyAsync(x => x.ClassName == ClassName);

            if (exists)
            {
                throw new ClassesBadRequestException(
                    $"Tên lớp {ClassName} đã tồn tại"
                );
            }
        }
        // Kiểm tra mã bộ môn có tồn tại không
        public async Task<Subject> GetSubjectAsync(int MaBM)
        {
            var Subject = await _appDbContext.Subjects
                .FindAsync(MaBM);

            if (Subject == null)
            {
                throw new ClassesBadRequestException(
                    $"Bộ môn '{MaBM}' không tồn tại.");
            }

            return Subject;
        }


    }
}