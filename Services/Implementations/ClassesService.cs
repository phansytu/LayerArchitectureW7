using System;
using StudentAPIw6.AutoMapper;
using StudentAPIw6.Context;
using Microsoft.EntityFrameworkCore;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.Validators.BusinessValidators;
using StudentAPIw6.Common.Wrappers;
using StudentAPIw6.Repository.Interfaces;
using StudentAPIw6.API.DTOs.response;
using StudentAPIw6.Services.Interfaces;
namespace StudentAPIw6.Services.Implementations
{
    public class ClassesService : IClassesService
    {
        private readonly IClassesRepository _repository;

        private readonly ClassesBusinessValidator _business;
        public ClassesService(IClassesRepository repository, ClassesBusinessValidator business)
        {
            _repository = repository;
            _business = business;
        }
        public async Task<ClassesResponseDTO> CreateClasses(ClassesRequestDTO.ClassesCreateDTO createClassesDTO)
        {

            await _business.CheckClassName(createClassesDTO.ClassName);
            var Subject = await _business.GetSubjectAsync(createClassesDTO.SubjectId);
            //chuyen sang entty
            var Classes = createClassesDTO.ToEntity();

            Classes.SubjectId = Subject.id;

            await _repository.AddAsync(Classes);
            await _repository.SaveChangesAsync();
            return Classes.ToResponse();
        }

        public async Task<bool> DeleteClasses(string key)
        {
            var lp = await _business.CheckIdClassCode(key);
            await _repository.DeleteAsync(lp);
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<PageResponse<ClassesResponseDTO>> GetAllClasses(PaginationRequest request)
        {
            var (data, totalCount) = await _repository.GetAllAsync(request);

            return new PageResponse<ClassesResponseDTO>
            {
                Data = ClassesMapper.ToResponseList(data),
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                PageNumber = request.PageNumber
            };

        }

        public async Task<ClassesResponseDTO> GetClassesById(string ClassCode)
        {
            var lp = await _business.CheckIdClassCode(ClassCode);
            return lp.ToResponse();
        }

        public async Task<List<ThongKeClasses>> ThongKeClasses()
        {
            var result = await _repository.ThongKeClassesAsync();
            return result;
        }

        public async Task<ClassesResponseDTO> UpdateClasses(string key, ClassesRequestDTO.ClassesUpdateDTO updateClassesDTO)
        {
            var lp = await _business.CheckIdClassCode(key);
            lp.updateEntity(updateClassesDTO);
            return lp.ToResponse();
        }
    }


}