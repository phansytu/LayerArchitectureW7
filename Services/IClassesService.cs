
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.API.DTOs.response;
namespace StudentAPIw6.Services.Interfaces
{
    public interface IClassesService
    {
        Task<PageResponse<ClassesResponseDTO>> GetAllClasses(PaginationRequest request);
        Task<ClassesResponseDTO> GetClassesById(string ClassesId);
        Task<ClassesResponseDTO> CreateClasses(ClassesRequestDTO.ClassesCreateDTO createClassesDTO);
        Task<ClassesResponseDTO> UpdateClasses(string key, ClassesRequestDTO.ClassesUpdateDTO updateClassesDTO);
        Task<bool> DeleteClasses(string ClassCode);
        Task<List<ThongKeClasses>> ThongKeClasses();
    }
}