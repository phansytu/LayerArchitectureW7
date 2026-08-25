using StudentAPIw6.Repository.Implementations;
using StudentAPIw6.Services.Implementations;
using StudentAPIw6.Services.Interfaces;
using StudentAPIw6.API.Validators.InputValidators;
using StudentAPIw6.API.Validators.BusinessValidators;
using StudentAPIw6.Repository.Interfaces;

namespace StudentAPIw6.API.Module
{
    public static class SubjectModule
    {
        public static IServiceCollection AddSubjectModule(this IServiceCollection services)
        {
            // Repository
            services.AddScoped<ISubjectRepository, SubjectRepository>();

            // Service
            services.AddScoped<ISubjectService, SubjectService>();

            // Validators
            services.AddScoped<SubjectValidator>();
            services.AddScoped<SubjectBusinessValidator>();

            return services;
        }
    }
}