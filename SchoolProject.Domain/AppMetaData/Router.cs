using System;

namespace SchoolProject.Domain.AppMetaData;

public static class Router
{
public const string root="Api";
public const string version="V1";
public const string rule =root+"/"+version+"/"; 

public static class StudentRouting
    {
         public const string Prefix=rule+"Student/";
         public const string list=Prefix+"list";
         public const string GetById=Prefix+"{id}";

        
    }

}
