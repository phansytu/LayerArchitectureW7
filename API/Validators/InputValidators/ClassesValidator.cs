using FluentValidation;
using StudentAPIw6.API.DTOs.Request;

namespace StudentAPIw6.API.Validators.InputValidators
{
    public class ClassesValidator
    {
        public class ClassesCreateValidator
            : AbstractValidator<ClassesRequestDTO.ClassesCreateDTO>
        {
            public ClassesCreateValidator()
            {
                RuleFor(x => x.ClassName)
                    .NotEmpty()
                    .WithMessage("Tên lớp không được để trống")
                    .MaximumLength(100)
                    .WithMessage("Tên lớp không được vượt quá 100 ký tự");

                RuleFor(x => x.ChuyenNganh)
                    .NotEmpty()
                    .WithMessage("Chuyên ngành không được để trống")
                    .MaximumLength(100)
                    .WithMessage("Chuyên ngành không được vượt quá 100 ký tự");
            }
        }
        public class ClassesUpdateValidator
            : AbstractValidator<ClassesRequestDTO.ClassesUpdateDTO>
        {
            public ClassesUpdateValidator()
            {
                RuleFor(x => x.ClassName)
                    .NotEmpty()
                    .WithMessage("Tên lớp không được để trống")
                    .MaximumLength(100)
                    .WithMessage("Tên lớp không được vượt quá 100 ký tự");

                RuleFor(x => x.ChuyenNganh)
                    .NotEmpty()
                    .WithMessage("Chuyên ngành không được để trống")
                    .MaximumLength(100)
                    .WithMessage("Chuyên ngành không được vượt quá 100 ký tự");
            }
        }
        public class ClassesDeleteValidator
            : AbstractValidator<ClassesRequestDTO.ClassesDeleteDTO>
        {
            public ClassesDeleteValidator()
            {
                RuleFor(x => x.ClassCode)
                    .NotEmpty()
                    .WithMessage("Mã lớp không được để trống")
                    .MaximumLength(20)
                    .WithMessage("Mã lớp không được vượt quá 20 ký tự");
            }
        }
    }
}