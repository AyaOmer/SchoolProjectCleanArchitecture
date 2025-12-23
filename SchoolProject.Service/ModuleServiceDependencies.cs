using Microsoft.Extensions.DependencyInjection;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.Repositries;
using SchoolProject.Service.Abstracts;
using SchoolProject.Service.Implementations;

namespace SchoolProject.Service;

public static class ModuleServiceDependencies
{
    public static  IServiceCollection AddServiceDependencies(this IServiceCollection service)
    {
        service.AddTransient<IStudentService,StudentService>();
        service.AddTransient<IDepartmentService,DepartmentService>();
        return service;
    }

}
 