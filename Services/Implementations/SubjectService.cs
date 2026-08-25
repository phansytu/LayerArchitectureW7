using System;
using StudentAPIw6.AutoMapper;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.Validators.BusinessValidators;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Repository.Interfaces;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.Services.Implementations
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repository;
        private readonly SubjectBusinessValidator _business;

        public SubjectService(ISubjectRepository repository, SubjectBusinessValidator business)
        {
            _repository = repository;
            _business = business;
        }

        public async Task<SubjectResponseDTO> CreateSubject(SubjectRequestDTO.CreateSubjectDTO createDTO)
        {
            await _business.CheckTenSubject(createDTO.tenMon);

            var Subject = createDTO.ToEntity();

            await _repository.AddAsync(Subject);
            await _repository.SaveChangesAsync();

            return Subject.ToResponse();
        }

        public async Task<bool> DeleteSubject(string maSubject)
        {
            var bm = await _business.CheckMaBM(maSubject);
            await _repository.DeleteAsync(bm);
            return await _repository.SaveChangesAsync();
        }

        public async Task<PageResponse<SubjectResponseDTO>> GetAllSubject(PaginationRequest request)
        {
            var (data, totalCount) = await _repository.GetAllAsync(request);

            return new PageResponse<SubjectResponseDTO>
            {
                Data = SubjectMapper.ToResponseList(data),
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                PageNumber = request.PageNumber
            };
        }

        public async Task<SubjectResponseDTO> GetSubjectByMa(string maSubject)
        {
            var bm = await _business.CheckMaBM(maSubject);
            return bm.ToResponse();
        }
        public async Task<SubjectResponseDTO> GetSubjectById(int id)
        {
            var bm = await _business.CheckId(id);
            return bm.ToResponse();
        }

        public async Task<SubjectResponseDTO> UpdateSubject(string maSubject, SubjectRequestDTO.UpdateSubjectDTO updateDTO)
        {
            var bm = await _business.CheckMaBM(maSubject);
            bm.updateEntity(updateDTO);

            await _repository.UpdateAsync(bm);
            await _repository.SaveChangesAsync();

            return bm.ToResponse();
        }
    }
}