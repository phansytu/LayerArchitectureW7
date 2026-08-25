using StudentAPIw6.Repository.Implementations;
using StudentAPIw6.Services.Implementations;
using StudentAPIw6.API.Validators.InputValidators;
using StudentAPIw6.API.Validators.BusinessValidators;
using StudentAPIw6.Repository.Interfaces;
using StudentAPIw6.Services.Interfaces;

namespace StudentAPIw6.API.Module
{
    public static class ClassesModule
    {
        public static IServiceCollection AddClassesModule(this IServiceCollection services)
        {
            // Repository
            services.AddScoped<IClassesRepository, ClassesRepository>();

            // Service
            services.AddScoped<IClassesService, ClassesService>();

            // Validators
            services.AddScoped<ClassesValidator>();
            services.AddScoped<ClassesBusinessValidator>();

            return services;
        }
    }
}