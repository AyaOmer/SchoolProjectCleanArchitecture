using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.Repositries;
using Microsoft.Extensions.DependencyInjection;
using SchoolProject.Infrastructure.InfrastructureBases;

namespace SchoolProject.Infrastructure;

public static class ModuleInfrastructureDependencies
{
    public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection service)
    {
        service.AddTransient<IStudentRepositry, StudentRepositry>();
        service.AddTransient<IDepartmentRepositry, DepartmentRepositry>();
       service.AddTransient<IInstructorRepositry, InstructorRepositry>();
       service.AddTransient<ISubjectRepositry, SubjectRepositry>();
        service.AddTransient(typeof(IRepositry<>), typeof(Repositry<>));
        return service;
    }
}
