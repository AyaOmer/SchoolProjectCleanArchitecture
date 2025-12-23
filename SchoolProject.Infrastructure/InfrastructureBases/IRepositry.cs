using System;
using Microsoft.EntityFrameworkCore.Storage;

namespace SchoolProject.Infrastructure.InfrastructureBases;

public interface IRepositry<T> where T : class
{
Task DeleteRangeAsync(ICollection<T>entities);
Task DeleteAsync(T entity);
Task<T?> GetByIdAsync(int Id);
Task SaveChangesAsync();
IDbContextTransaction BeginTransaction();
void commit();
void RollBack();
IQueryable<T> GetTableNoTracking();
IQueryable<T> GetTableAsTracking(); 
Task<T>AddAsync(T entity);
Task AddRangeAsync(ICollection<T>entities);
Task UpdateRangeAsync(ICollection<T>entities);
Task UpdateAsync(T entity);
}
