using System;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Domain.Entities;
using SchoolProject.Domain.Helpers;
using SchoolProject.Infrastructure.Abstracts;
using SchoolProject.Infrastructure.Repositries;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Service.Implementations;

public class StudentService : IStudentService
{
    //field
    private readonly IStudentRepositry _studentRepositry;
    // Constructor
    public StudentService(IStudentRepositry studentRepositry)
    {
        _studentRepositry = studentRepositry;
    }

    public async Task<string> AddAsync(Student student)
    {

        //check

        await _studentRepositry.AddAsync(student);
        return "Success";
    }

    public async Task<string> DeleteAsync(Student student)
    {
        var trans = _studentRepositry.BeginTransaction();
        try
        {
            await _studentRepositry.DeleteAsync(student);
            await trans.CommitAsync();
            return "Success";
        }
        catch
        {
            await trans.RollbackAsync();
            return "Faild";
        }

    }

    public async Task<string> EditAsync(Student student)
    {
        await _studentRepositry.UpdateAsync(student);
        return "Success";
    }

    public IQueryable<Student> FilterStudentQuerable(StudentEnum studentEnum, string? search)
    {
        var quaerble = _studentRepositry.GetTableNoTracking().Include(d => d.Department).AsQueryable();
        int count =quaerble.Count();
        if (!string.IsNullOrWhiteSpace(search))
            quaerble = quaerble.Where(x => x.NameEn.Contains(search) || x.Address.Contains(search));
        switch (studentEnum)
        {
            case StudentEnum.StudID:
                quaerble = quaerble.OrderBy(x => x.StudID);
                break;
            case StudentEnum.Address:
                quaerble = quaerble.OrderBy(x => x.Address.Trim());
                break;
            case StudentEnum.DepartmentName:
                quaerble = quaerble.OrderBy(x => x.Department.DName.Trim());
                break;
            case StudentEnum.Name:
                quaerble = quaerble.OrderBy(x =>  x.NameEn.Trim());
                break;
            default:
                quaerble = quaerble.OrderBy(x => x.StudID);
                break;

        }
        int count2 =quaerble.Count();
        return quaerble;
    }

    public IQueryable<Student> GetStudentByDepartmentIdQueryable(int DID)
    {
        return _studentRepositry.GetTableNoTracking().Where(x=>x.DID.Equals(DID)).AsQueryable();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        var student = _studentRepositry.GetTableNoTracking()
        .Include(x => x.Department)
        .Where(x => x.StudID.Equals(id)).FirstOrDefault();
        return student;
    }

    public async Task<List<Student>> GetStudentListAsync()
    {
        return await _studentRepositry.GetStudentListRepositry();
    }

    public IQueryable<Student> GetStudentQueryable()
    {
        return _studentRepositry.GetTableNoTracking().Include(d => d.Department).AsQueryable();
    }

    public async Task<bool> IsNameExist(string name)
    {
        var studentExisting = _studentRepositry.GetTableNoTracking()
        .Where(x => x.NameEn.Equals(name)).FirstOrDefault();
        if (studentExisting == null) return false;
        return true;
    }

    public async Task<bool> IsNameExistExcludeSelf(string name, int id)
    {
        var studentExisting = await _studentRepositry.GetTableNoTracking()
         .Where(x => x.NameEn.Equals(name) && !x.StudID.Equals(id)).FirstOrDefaultAsync();
        if (studentExisting == null) return false;
        return true;
    }
    //handle Function


}
