
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Common.Wrappers;
namespace StudentAPIw6.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PageResponse<StudentResponseDTO>> GetAll(StudentQueryRequest request);

        //getbyid
        Task<StudentResponseDTO> GetStudentByMsv(string StudentCode);
        Task<StudentResponseDTO> GetStudentById(int id);
        //create
        Task<StudentResponseDTO> CreateStudent(StudentRequestDTO.StudentCreateDTO createStudentDTO);
        //update
        Task<StudentResponseDTO> UpdateStudent(string StudentCode, StudentRequestDTO.StudentUpdateDTO updateStudentDTO);
        //delete
        Task<bool> DeleteStudent(string StudentCode);
        Task<PageResponse<StudentAdvancedDTO>> GetPagedAdvancedAsync(StudentAdvancedRequest request);
        Task<StudentResponseDTO> PatchUpdateStudent(string StudentCode, StudentRequestDTO.StudentPatchDTO patchDTO);

    }
}