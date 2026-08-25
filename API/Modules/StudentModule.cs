
using StudentAPIw6.Services.Implementations;
using StudentAPIw6.Services.Interfaces;
using StudentAPIw6.API.Validators.InputValidators;
using StudentAPIw6.API.Validators.BusinessValidators;
using StudentAPIw6.Repository.Interfaces;

namespace StudentAPIw6.API.Module
{
    public static class StudentModule
    {
        public static IServiceCollection AddStudentModule(this IServiceCollection services)
        {
            // Repository
            services.AddScoped<IStudentRepository, StudentRepository>();

            // Service
            services.AddScoped<IStudentService, StudentService>();

            // Validators
            services.AddScoped<StudentValidator>();
            services.AddScoped<StudentBusinessValidator>();

            return services;
        }
    }
}