using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using StudentAPIw6.Model;
using StudentAPIw6.Context;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Repository.Interfaces;


namespace StudentAPIw6.Services.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _appDbContext;
        private readonly string _connectionString;

        public StudentRepository(AppDbContext appDbContext, IConfiguration configuration)
        {
            _appDbContext = appDbContext;
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }


        public async Task<(List<Student> Data, int TotalCount)> GetAllAsync(StudentQueryRequest request)
        {
            var query = _appDbContext.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                query = query.Where(x =>
                    x.StudentCode.Contains(request.Keyword) ||
                    x.Name.Contains(request.Keyword) ||
                    x.Email.Contains(request.Keyword));
            }

            if (request.Gender.HasValue)
                query = query.Where(x => x.Gender == request.Gender.Value);

            if (request.DiemTu.HasValue)
                query = query.Where(x => x.DiemTB >= request.DiemTu.Value);

            if (request.DiemDen.HasValue)
                query = query.Where(x => x.DiemTB <= request.DiemDen.Value);

            query = request.SortBy?.ToLower() switch
            {
                "Name" => request.Descending
                    ? query.OrderByDescending(x => x.Name)
                    : query.OrderBy(x => x.Name),
                "diemtb" => request.Descending
                    ? query.OrderByDescending(x => x.DiemTB)
                    : query.OrderBy(x => x.DiemTB),
                _ => query
            };

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        public async Task<Student?> GetByIdAsync(int id)
            => await _appDbContext.Students.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Student?> GetByMsvAsync(string StudentCode)
            => await _appDbContext.Students.FirstOrDefaultAsync(x => x.StudentCode == StudentCode);

        public async Task AddAsync(Student student)
            => await _appDbContext.Students.AddAsync(student);

        public Task UpdateAsync(Student student)
        {
            _appDbContext.Students.Update(student);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Student student)
        {
            _appDbContext.Students.Remove(student);
            return Task.CompletedTask;
        }

        public async Task<bool> SaveChangesAsync()
            => await _appDbContext.SaveChangesAsync() > 0;



        public async Task<PageResponse<StudentAdvancedDTO>> GetPagedAdvancedAsync(StudentAdvancedRequest request)
        {
            var response = new PageResponse<StudentAdvancedDTO>
            {
                PageNumber = request.PageIndex,
                PageSize = request.PageSize
            };

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("sp_Student_GetPagedAdvanced", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@PageIndex", request.PageIndex);
            command.Parameters.AddWithValue("@PageSize", request.PageSize);
            command.Parameters.AddWithValue("@Keyword", (object?)request.Keyword ?? DBNull.Value);
            command.Parameters.AddWithValue("@ClassesId", (object?)request.ClassesId ?? DBNull.Value);
            command.Parameters.AddWithValue("@SubjectId", (object?)request.SubjectId ?? DBNull.Value);
            command.Parameters.AddWithValue("@MinDiem", (object?)request.MinDiem ?? DBNull.Value);
            command.Parameters.AddWithValue("@MaxDiem", (object?)request.MaxDiem ?? DBNull.Value);

            var totalRecordsParameter = new SqlParameter("@TotalRecords", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(totalRecordsParameter);

            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync())

            {

                while (await reader.ReadAsync())
                {
                    response.Data.Add(new StudentAdvancedDTO
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("id")),
                        Msv = reader.GetString(reader.GetOrdinal("msv")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Gender = reader.IsDBNull(reader.GetOrdinal("Gender"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("Gender")),
                        DateOfBirth = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))),
                        Email = reader.IsDBNull(reader.GetOrdinal("email"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("email")),
                        DiemTb = reader.GetDecimal(reader.GetOrdinal("diemTb")),
                        ClassName = reader.GetString(reader.GetOrdinal("ClassName")),
                        TenMon = reader.GetString(reader.GetOrdinal("tenMon"))
                    });
                }
            }

            response.TotalCount = totalRecordsParameter.Value == DBNull.Value
    ? 0
    : Convert.ToInt32(totalRecordsParameter.Value);

            response.TotalPages = (int)Math.Ceiling((double)response.TotalCount / request.PageSize);

            return response;
        }
    }
}