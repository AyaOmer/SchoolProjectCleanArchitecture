using System;

namespace SchoolProject.Core.Wrappers;

public class PaginatedResult<T> where T : class
{
    public PaginatedResult(bool succeeded, List<T> data,
     List<string>? messages, int totalCount = 0, int currentPage = 1, int pageSize = 10)
    {
        
        Succeeded = succeeded;
        Data = data;
        Messages = messages ?? new();
        TotalCount = totalCount;
        CurrentPage = currentPage;
        TotalPages =(int) Math.Ceiling(totalCount/(double)pageSize);
        PageSize = pageSize;
    }
    public static PaginatedResult<T> Success(List<T> data,int count,int page,int pageSize)
    {
        return new (true,data,new List<string>(),count,page,pageSize);
    }
    public List<T> Data { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public object ?Meta { get; set; }
    public int PageSize { get; set; }

    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
    public List<string> Messages { get; set; } = new();

    public bool Succeeded { get; set; }


}
