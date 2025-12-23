using System;
using System.Net;

namespace SchoolProject.Core.Bases;

public class Response<T>
{
    public HttpStatusCode StatusCode { get; set; }
    public object Meta { get; set; }
    public bool Succeeded { get; set; }
    public string  Message { get; set; }

    public List<string> Errors { get; set; }
    public T Data { get; set; }
    public Response()
    {
        
    }
public Response<T> UnprocessableEntity<T>(string Message = null)
{
    return new Response<T>()
    {
        StatusCode = System.Net.HttpStatusCode.UnprocessableEntity,
        Succeeded = false,
        Message = Message == null ? "Unprocessable Entity" : Message
    };
}
    public Response(T data,string message=null )
    {
        Succeeded=true;
        message=message;
        Data =data;
    }
    public Response(string message)
    {
        Succeeded=false;
        message=message;
        
    }
    public Response(string message,bool succeeded )
    {
        Succeeded=succeeded;
        message=message;
        
    }

}
