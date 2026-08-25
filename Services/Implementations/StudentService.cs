using StudentAPIw6.AutoMapper;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.Validators.BusinessValidators;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Repository.Interfaces;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly StudentBusinessValidator _businessValidator;

        public StudentService(
            IStudentRepository repository,
            StudentBusinessValidator businessValidator)
        {
            _repository = repository;
            _businessValidator = businessValidator;
        }

        public async Task<PageResponse<StudentResponseDTO>> GetAll(StudentQueryRequest request)
        {
            var (data, totalCount) = await _repository.GetAllAsync(request);

            return new PageResponse<StudentResponseDTO>
            {
                Data = StudentMapper.ToResponseList(data.AsQueryable()),
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                PageNumber = request.PageNumber
            };
        }

        public async Task<StudentResponseDTO> GetStudentById(int id)
        {
            var sv = await _businessValidator.CheckId(id); // validator cũng nên gọi qua repository, không đụng DbContext
            return sv.ToResponse();
        }

        public async Task<StudentResponseDTO> GetStudentByMsv(string StudentCode)
        {
            var sv = await _businessValidator.CheckMsv(StudentCode);
            return sv.ToResponse();
        }

        public async Task<StudentResponseDTO> CreateStudent(StudentRequestDTO.StudentCreateDTO createStudentDTO)
        {
            await _businessValidator.CheckEmail(createStudentDTO.Email);

            var student = createStudentDTO.ToEntity();
            await _repository.AddAsync(student);
            await _repository.SaveChangesAsync(); // trước đây thiếu -> giờ có

            return student.ToResponse();
        }

        public async Task<StudentResponseDTO> UpdateStudent(string StudentCode, StudentRequestDTO.StudentUpdateDTO updateStudentDTO)
        {
            var sv = await _businessValidator.CheckIdMsv(StudentCode);
            sv.updateEntity(updateStudentDTO);

            await _repository.UpdateAsync(sv);
            await _repository.SaveChangesAsync();

            return sv.ToResponse();
        }

        public async Task<bool> DeleteStudent(string StudentCode)
        {
            var sv = await _businessValidator.CheckMsv(StudentCode);
            await _repository.DeleteAsync(sv);
            return await _repository.SaveChangesAsync();
        }

        public async Task<PageResponse<StudentAdvancedDTO>> GetPagedAdvancedAsync(StudentAdvancedRequest request)
        {
            if (request.PageIndex < 1) request.PageIndex = 1;
            if (request.PageSize < 1) request.PageSize = 10;

            if (request.MinDiem.HasValue && request.MaxDiem.HasValue && request.MinDiem > request.MaxDiem)
                throw new ArgumentException("Điểm tối thiểu không được lớn hơn điểm tối đa.");

            return await _repository.GetPagedAdvancedAsync(request);
        }
        public async Task<StudentResponseDTO> PatchUpdateStudent(
    string StudentCode,
    StudentRequestDTO.StudentPatchDTO patchDTO)
        {
            var sv = await _businessValidator.CheckIdMsv(StudentCode);

            if (patchDTO.Name != null)
                sv.Name = patchDTO.Name;

            if (patchDTO.Gender.HasValue)
                sv.Gender = patchDTO.Gender.Value;

            if (patchDTO.DateOfBirth.HasValue)
                sv.DateOfBirth = patchDTO.DateOfBirth.Value;

            if (patchDTO.Email != null)
                sv.Email = patchDTO.Email;

            if (patchDTO.DiemTB.HasValue)
                sv.DiemTB = patchDTO.DiemTB.Value;

            await _repository.UpdateAsync(sv);
            await _repository.SaveChangesAsync();

            return sv.ToResponse();
        }



    }
}