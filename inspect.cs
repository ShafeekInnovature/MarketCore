using System;
using System.Reflection;

class Program
{
    static void Main()
    {
        var libPath = @"C:\Users\MuhammedSahad\.nuget\packages\swashbuckle.aspnetcore.swaggergen\10.1.7\lib\net9.0\Swashbuckle.AspNetCore.SwaggerGen.dll";
        var asm = Assembly.LoadFrom(libPath);
        var type = asm.GetType("Microsoft.Extensions.DependencyInjection.SwaggerGenOptionsExtensions");
        
        foreach (var method in type.GetMethods())
        {
            if (method.Name == "AddSecurityDefinition")
            {
                Console.WriteLine("AddSecurityDefinition found");
                var parameters = method.GetParameters();
                foreach (var param in parameters)
                {
                    Console.WriteLine("Param Type: " + param.ParameterType.FullName);
                }
            }
        }
    }
}
