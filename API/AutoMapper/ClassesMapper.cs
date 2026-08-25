using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;
using StudentAPIw6.Model;
namespace StudentAPIw6.AutoMapper
{
    public static class ClassesMapper
    {
        //create -> entity
        public static Classes ToEntity(this ClassesRequestDTO.ClassesCreateDTO createClassesDTO)
        {
            return new Classes
            {
                ClassName = createClassesDTO.ClassName,
                ChuyenNganh = createClassesDTO.ChuyenNganh,
                SubjectId = createClassesDTO.SubjectId
            };
        }
        // entity -> response
        public static ClassesResponseDTO ToResponse(this Classes Classes)
        {
            return new ClassesResponseDTO
            {
                Id = Classes.Id,
                ClassCode = Classes.ClassCode,
                ClassName = Classes.ClassName,
                ChuyenNganh = Classes.ChuyenNganh,
                SubjectId = Classes.SubjectId
            };
        }
        // update -> entity
        public static void updateEntity(this Classes Classes, ClassesRequestDTO.ClassesUpdateDTO updateClassesDTO)
        {
            Classes.ClassName = updateClassesDTO.ClassName;
            Classes.ChuyenNganh = updateClassesDTO.ChuyenNganh;
        }
        // entity -> response
        public static List<ClassesResponseDTO> ToResponseList(this IEnumerable<Classes> Classess)
        {
            return Classess.Select(lp => lp.ToResponse()).ToList();

        }

    }
}