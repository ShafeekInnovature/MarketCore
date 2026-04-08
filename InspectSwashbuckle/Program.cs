using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        var libPath = @"C:\Users\MuhammedSahad\.nuget\packages\microsoft.openapi\2.4.1\lib\net8.0\Microsoft.OpenApi.dll";
        var asm = Assembly.LoadFrom(libPath);
        var type = asm.GetType("Microsoft.OpenApi.OpenApiSecuritySchemeReference");
        foreach(var prop in type.GetProperties())
        {
            Console.WriteLine(prop.Name + " : " + prop.PropertyType.Name);
        }
    }
}
