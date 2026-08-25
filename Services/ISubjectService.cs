using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.Common.Wrappers;


namespace StudentAPIw6.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<PageResponse<SubjectResponseDTO>> GetAllSubject(PaginationRequest request);
        Task<SubjectResponseDTO> GetSubjectByMa(string maSubject);
        Task<SubjectResponseDTO> GetSubjectById(int id);
        Task<SubjectResponseDTO> CreateSubject(SubjectRequestDTO.CreateSubjectDTO createDTO);
        Task<SubjectResponseDTO> UpdateSubject(string maSubject, SubjectRequestDTO.UpdateSubjectDTO updateDTO);
        Task<bool> DeleteSubject(string maSubject);

    }
}