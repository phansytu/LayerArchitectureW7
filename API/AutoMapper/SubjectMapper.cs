using StudentAPIw6.Model;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;

namespace StudentAPIw6.AutoMapper
{
    public static class SubjectMapper
    {
        // Entity -> Response DTO
        public static SubjectResponseDTO ToResponse(this Subject Subject)
        {
            return new SubjectResponseDTO
            {
                id = Subject.id,
                tenMon = Subject.maBM,
                maBM = Subject.tenBM
            };
        }

        // List Entity -> List Response DTO
        public static List<SubjectResponseDTO> ToResponseList(this IEnumerable<Subject> Subjects)
        {
            return Subjects.Select(x => x.ToResponse()).ToList();
        }

        // Create DTO -> Entity
        public static Subject ToEntity(this SubjectRequestDTO.CreateSubjectDTO dto)
        {
            return new Subject
            {
                tenBM = dto.tenMon
            };
        }


        public static void updateEntity(this Subject Subject, SubjectRequestDTO.UpdateSubjectDTO dto)
        {
            Subject.tenBM = dto.tenMon;
        }
    }
}