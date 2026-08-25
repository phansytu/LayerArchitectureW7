using System;
using FluentValidation;
using StudentAPIw6.API.DTOs.Request;

namespace StudentAPIw6.API.Validators.InputValidators
{
    public class StudentValidator
    {
        public class StudentCreateValidator : AbstractValidator<StudentRequestDTO.StudentCreateDTO>
        {
            public StudentCreateValidator()
            {
                RuleFor(x => x.Name)
                    .NotEmpty()
                    .WithMessage("Họ tên không được để trống")
                    .MaximumLength(100)
                    .WithMessage("Họ tên không được vượt quá 100 ký tự");

                RuleFor(x => x.Email)
                    .NotEmpty()
                    .WithMessage("Email không được để trống")
                    .EmailAddress()
                    .WithMessage("Email không hợp lệ")
                    .MaximumLength(150)
                    .WithMessage("Email không được vượt quá 150 ký tự");

                RuleFor(x => x.DateOfBirth)
                    .LessThan(DateOnly.FromDateTime(DateTime.Today))
                    .WithMessage("Ngày sinh phải nhỏ hơn ngày hiện tại");

                RuleFor(x => x.DiemTB)
                    .InclusiveBetween(0, 10)
                    .WithMessage("Điểm trung bình phải từ 0 đến 10");

                RuleFor(x => x.ClassesId)
                    .NotNull()
                    .WithMessage("Id lớp không được để trống");
            }
        }

        // 2. Validator cho Update DTO
        public class StudentUpdateValidator : AbstractValidator<StudentRequestDTO.StudentUpdateDTO>
        {
            public StudentUpdateValidator()
            {
                RuleFor(x => x.Name)
                    .NotEmpty()
                    .WithMessage("Họ tên không được để trống")
                    .MaximumLength(100)
                    .WithMessage("Họ tên không được vượt quá 100 ký tự");

                RuleFor(x => x.Email)
                    .NotEmpty()
                    .WithMessage("Email không được để trống")
                    .EmailAddress()
                    .WithMessage("Email không hợp lệ")
                    .MaximumLength(150)
                    .WithMessage("Email không được vượt quá 150 ký tự");

                RuleFor(x => x.DateOfBirth)
                    .LessThan(DateOnly.FromDateTime(DateTime.Today))
                    .WithMessage("Ngày sinh phải nhỏ hơn ngày hiện tại");

                RuleFor(x => x.DiemTB)
                    .InclusiveBetween(0, 10)
                    .WithMessage("Điểm trung bình phải từ 0 đến 10");

                RuleFor(x => x.ClassesId)
                    .NotNull()
                    .WithMessage("Id lớp phải tồn tại trong lớp học");
            }
        }
    }
}