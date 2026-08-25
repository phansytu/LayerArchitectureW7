using System.Linq;

using StudentAPIw6.Model;
using static StudentAPIw6.API.Exceptions.StudentException;
using FluentValidation;
using StudentAPIw6.Context;
using Microsoft.EntityFrameworkCore;
namespace StudentAPIw6.API.Validators.BusinessValidators
{
    public class StudentBusinessValidator
    {
        private readonly AppDbContext _appDbContext;

        public StudentBusinessValidator(
            AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task CheckEmail(string email)
        {
            var exists = await _appDbContext.Students
                .AnyAsync(s => s.Email == email);

            if (exists)
            {
                throw new StudentBadRequestException(
                    $"Email {email} đã tồn tại"
                );
            }
        }
        public async Task<Student> CheckIdMsv(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Mã hoặc Id sinh học không được để trống.");
            }
            if (int.TryParse(key, out int id))
            {
                var byId = await _appDbContext.Students
                .FindAsync(id);
                if (byId == null)
                {
                    throw new StudentNotFoundException($"Lớp học có Id {id} không tồn tại.");
                }
                return byId;
            }
            var ByMa = await _appDbContext.Students
                .FirstOrDefaultAsync(x => x.StudentCode == key);
            if (ByMa == null)
            {
                throw new StudentNotFoundException(
                    $"Lớp {key} không tồn tại"
                );
            }
            return ByMa;
        }
        public async Task<Student> CheckId(int id)
        {
            var byId = await _appDbContext.Students
               .FindAsync(id);
            if (byId == null)
            {
                throw new StudentNotFoundException($"sinh vien có Id {id} không tồn tại.");
            }
            return byId;
        }
        public async Task<Student> CheckMsv(string msv)
        {
            var ByMa = await _appDbContext.Students
               .FirstOrDefaultAsync(x => x.StudentCode == msv);
            if (ByMa == null)
            {
                throw new StudentNotFoundException(
                    $"Lớp {msv} không tồn tại"
                );
            }
            return ByMa;
        }
    }
}