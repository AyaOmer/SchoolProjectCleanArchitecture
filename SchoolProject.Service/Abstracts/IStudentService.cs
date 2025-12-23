using System;
using SchoolProject.Domain.Entities;
using SchoolProject.Domain.Helpers;

namespace SchoolProject.Service.Abstracts;

public interface IStudentService
{
    public Task<List<Student>> GetStudentListAsync();
    public Task<Student?> GetStudentByIdAsync(int id);
    public Task<string> AddAsync(Student student);
    public Task<string> EditAsync(Student student);
    public Task<string> DeleteAsync(Student student);
    public IQueryable<Student> GetStudentQueryable();
    public IQueryable<Student> GetStudentByDepartmentIdQueryable(int DID);
    public IQueryable<Student> FilterStudentQuerable(StudentEnum orderEnum, string? search);
    public Task<bool> IsNameExist(string name);
    public Task<bool> IsNameExistExcludeSelf(string name, int id);

}
