
using StudentAPIw6.Model;
using StudentAPIw6.API.DTOs.Request;
using StudentAPIw6.API.DTOs.Response;


namespace StudentAPIw6.AutoMapper
{
    public static class StudentMapper
    {
        // create -> entity
        public static Student ToEntity(this StudentRequestDTO.StudentCreateDTO createStudentDTO)
        {
            return new Student
            {

                Name = createStudentDTO.Name,
                DateOfBirth = createStudentDTO.DateOfBirth,
                Gender = createStudentDTO.Gender,
                Email = createStudentDTO.Email,
                DiemTB = createStudentDTO.DiemTB,
                ClassesId = createStudentDTO.ClassesId
            };
        }
        // entity -> response
        public static StudentResponseDTO ToResponse(this Student student)
        {
            return new StudentResponseDTO
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                Name = student.Name,
                DateOfBirth = student.DateOfBirth,
                Gender = student.Gender ? "Nam" : "Nữ",
                Email = student.Email,
                DiemTB = student.DiemTB,
                ClassesId = student.ClassesId
            };
        }
        // update -> entity
        public static void updateEntity(this Student student, StudentRequestDTO.StudentUpdateDTO updateStudentDTO)
        {

            student.Name = updateStudentDTO.Name;
            student.DateOfBirth = updateStudentDTO.DateOfBirth;
            student.Gender = updateStudentDTO.Gender;
            student.Email = updateStudentDTO.Email;
            student.DiemTB = updateStudentDTO.DiemTB;
            student.ClassesId = updateStudentDTO.ClassesId;
        }
        // entity -> response
        public static List<StudentResponseDTO> ToResponseList(this IEnumerable<Student> students)
        {
            return students.Select(student => student.ToResponse()).ToList();

        }


    }
}