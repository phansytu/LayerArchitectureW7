using System.Data;
using Microsoft.Data.SqlClient;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Model.Views;
using StudentAPIw6.Repository.Interfaces;

namespace StudentAPIw6.Repository.Implementations
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly string _connectionString;

        public DashboardRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // sp_Dashboard_GetSummaryStats
        public async Task<DashboardSummaryDTO> GetSummaryStatsAsync()
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand("sp_Dashboard_GetSummaryStats", connection);
            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();

            DashboardSummaryDTO result;

            using (var reader = await command.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    return new DashboardSummaryDTO();

                result = new DashboardSummaryDTO
                {
                    TongSoStudent = reader.GetInt32(reader.GetOrdinal("TongSoStudent")),
                    TongSoLop = reader.GetInt32(reader.GetOrdinal("TongSoLop")),
                    TongSoSubject = reader.GetInt32(reader.GetOrdinal("TongSoSubject")),
                    DiemTrungBinhToanTruong = Convert.ToDouble(reader["DiemTrungBinhToanTruong"]),
                    SoStudentGioi = reader.GetInt32(reader.GetOrdinal("SoStudentGioi"))
                };
            }

            return result;
        }

        // vw_DashBoard_ChiTietStudent (có filter + paging)
        public async Task<PageResponse<DetailReportStudent>> GetDetailReportStudentAsync(DashBoardChiTietRequest request)
        {
            var response = new PageResponse<DetailReportStudent>
            {
                PageNumber = request.PageIndex,
                PageSize = request.PageSize
            };

            var sql = @"
                SELECT *, COUNT(*) OVER() AS TotalCount
                FROM dbo.vw_DashBoard_ChiTietStudent
                WHERE (@Keyword IS NULL OR Name LIKE N'%' + @Keyword + '%' OR MaStudent LIKE '%' + @Keyword + '%')
                  AND (@ClassesId IS NULL OR ClassesId = @ClassesId)
                  AND (@SubjectId IS NULL OR SubjectId = @SubjectId)
                ORDER BY StudentId DESC
                OFFSET (@PageIndex - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Keyword", (object?)request.Keyword ?? DBNull.Value);
            command.Parameters.AddWithValue("@ClassesId", (object?)request.ClassesId ?? DBNull.Value);
            command.Parameters.AddWithValue("@SubjectId", (object?)request.SubjectId ?? DBNull.Value);
            command.Parameters.AddWithValue("@PageIndex", request.PageIndex);
            command.Parameters.AddWithValue("@PageSize", request.PageSize);

            await connection.OpenAsync();

            int totalCount = 0;

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    totalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"));

                    response.Data.Add(new DetailReportStudent
                    {
                        StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
                        MaStudent = reader.GetString(reader.GetOrdinal("MaStudent")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Gender = reader.GetBoolean(reader.GetOrdinal("Gender")),
                        GenderText = reader.GetString(reader.GetOrdinal("GenderText")),
                        DateOfBirth = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))),
                        Age = reader.GetInt32(reader.GetOrdinal("Age")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        DiemTB = Convert.ToDouble(reader["DiemTB"]),
                        XepLoai = reader.GetString(reader.GetOrdinal("XepLoai")),
                        ClassesId = reader.IsDBNull(reader.GetOrdinal("ClassesId")) ? null : reader.GetInt32(reader.GetOrdinal("ClassesId")),
                        ClassCode = reader.GetString(reader.GetOrdinal("ClassCode")),
                        ClassName = reader.GetString(reader.GetOrdinal("ClassName")),
                        ChuyenNganh = reader.GetString(reader.GetOrdinal("ChuyenNganh")),
                        SubjectId = reader.IsDBNull(reader.GetOrdinal("SubjectId")) ? null : reader.GetInt32(reader.GetOrdinal("SubjectId")),
                        TenSubject = reader.GetString(reader.GetOrdinal("TenSubject"))
                    });
                }
            }

            response.TotalCount = totalCount;
            response.TotalPages = request.PageSize > 0
                ? (int)Math.Ceiling((double)totalCount / request.PageSize)
                : 0;

            return response;
        }

        // vw_DashBoard_StatisticsByClass
        public async Task<List<StatisticsByClass>> GetDashBoardStatisticsByClassAsync()
        {
            var result = new List<StatisticsByClass>();

            var sql = "SELECT * FROM dbo.vw_DashBoard_StatisticsByClass ORDER BY ClassesId;";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    result.Add(new StatisticsByClass
                    {
                        ClassesId = reader.GetInt32(reader.GetOrdinal("ClassesId")),
                        ClassCode = reader.GetString(reader.GetOrdinal("ClassCode")),
                        ClassName = reader.GetString(reader.GetOrdinal("ClassName")),
                        ChuyenNganh = reader.GetString(reader.GetOrdinal("ChuyenNganh")),
                        TenSubject = reader.GetString(reader.GetOrdinal("TenSubject")),
                        TongSoStudent = reader.GetInt32(reader.GetOrdinal("TongSoStudent")),
                        SoNam = reader.GetInt32(reader.GetOrdinal("SoNam")),
                        SoNu = reader.GetInt32(reader.GetOrdinal("SoNu")),
                        DiemTrungBinhLop = Convert.ToDouble(reader["DiemTrungBinhLop"]),
                        DiemCaoNhat = Convert.ToDouble(reader["DiemCaoNhat"]),
                        DiemThapNhat = Convert.ToDouble(reader["DiemThapNhat"])
                    });
                }
            }

            return result;
        }
    }
}