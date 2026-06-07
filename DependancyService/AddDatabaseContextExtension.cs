using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BcwebtonTechnologies.EntityFramework.V2;
using Microsoft.Extensions.DependencyInjection;
namespace BcwebtonTechnologies.EntityFramework
{
    public static class AddDatabaseContextExtension
    {
        public static IServiceCollection AddDatabaseContext<T>(this IServiceCollection services,Func<DatabaseOptions,DatabaseOptions>? builder,LifeTime? lifeTime=null) where T: DatabaseContext
        {

            DatabaseOptions databaseOptions = new DatabaseOptions();
            if (builder != null)
            {
                databaseOptions = builder.Invoke(databaseOptions);
                if (lifeTime == null)
                {
                    services.AddScoped(option => databaseOptions);
                    services.AddScoped<T>();
                }else if(lifeTime == LifeTime.Trainst)
                {
                    services.AddTransient(option => databaseOptions);
                    services.AddTransient<T>();
                }
                else if(lifeTime == LifeTime.Scope)
                {
                    services.AddScoped(option => databaseOptions);
                    services.AddScoped<T>();
                }
            }

            


            return services;
        }  
        public static IServiceCollection AddEntityDbContext<T>(this IServiceCollection services,Func<DatabaseOptions,DatabaseOptions>? builder,LifeTime? lifeTime=null) where T: DbContext
        {

            DatabaseOptions databaseOptions = new DatabaseOptions();
            if (builder != null)
            {
                databaseOptions = builder.Invoke(databaseOptions);
                if (lifeTime == null)
                {
                    services.AddScoped(option => databaseOptions);
                    services.AddScoped<T>();
                }else if(lifeTime == LifeTime.Trainst)
                {
                    services.AddTransient(option => databaseOptions);
                    services.AddTransient<T>();
                }
                else if(lifeTime == LifeTime.Scope)
                {
                    services.AddScoped(option => databaseOptions);
                    services.AddScoped<T>();
                }
            }

            


            return services;
        }  
        public static IServiceCollection AddDatabaseContext(this IServiceCollection services,Func<DatabaseOptions,DatabaseOptions>? builder, Assembly? contextAssembly=null,LifeTime? lifeTime=null)
        {

            DatabaseOptions databaseOptions = new DatabaseOptions();
            if (contextAssembly ==null) contextAssembly = Assembly.GetCallingAssembly();
            Type? applicationDbContext = contextAssembly.GetTypes().FirstOrDefault(x => x.IsAssignableFrom(typeof(DatabaseContext)));
            if (applicationDbContext != null)
            {
                if (builder != null)
                {
                    databaseOptions = builder.Invoke(databaseOptions);
                    if (lifeTime == null)
                    {
                        services.AddScoped(option => databaseOptions);
                        services.AddScoped(applicationDbContext);
                    }
                    else if (lifeTime == LifeTime.Trainst)
                    {
                        services.AddTransient(option => databaseOptions);
                        services.AddTransient(applicationDbContext);
                    }
                    else if (lifeTime == LifeTime.Scope)
                    {
                        services.AddScoped(option => databaseOptions);
                        services.AddScoped(applicationDbContext);
                    }
                }
            }
            


            return services;
        }
        public static IServiceCollection AddDatabaseContextWithWindowAuth<T>(this IServiceCollection services,string databaseName, string instanceName = "SQLEXPRESS", LifeTime? lifeTime=null) where T: DatabaseContext
        {
            DatabaseOptions databaseOptions = new DatabaseOptions();
            databaseOptions.ConnectionStringBuilder = ConnectionStringBuilder.UseDefaultBuilder(databaseName,instanceName);
            if (lifeTime == null)
            {
                services.AddScoped(option => databaseOptions);
                services.AddScoped<T>();
            }
            else if (lifeTime == LifeTime.Trainst)
            {
                services.AddTransient(option => databaseOptions);
                services.AddTransient<T>();
            }
            else if (lifeTime == LifeTime.Scope)
            {
                services.AddScoped(option => databaseOptions);
                services.AddScoped<T>();
            }
            return services;
        }
        //Add the Database context using entityframework connection
        public static IServiceCollection AddDatabaseContextConnection<T>(this IServiceCollection services, DbConnection builder,LifeTime? lifeTime =null) where T:DatabaseContext
        {
            DatabaseOptions databaseOptions = new DatabaseOptions();
            databaseOptions.Connection = builder;
            if (lifeTime == null)
            {
                services.AddScoped(option => databaseOptions);
                services.AddScoped<T>();
            }
            else if (lifeTime == LifeTime.Trainst)
            {
                services.AddTransient(option => databaseOptions);
                services.AddTransient<T>();
            }
            else if (lifeTime == LifeTime.Scope)
            {
                services.AddScoped(option => databaseOptions);
                services.AddScoped<T>();
            }
            return services;
        }
   
    
    
    
    
    }



    public enum LifeTime
    {
        Trainst, Scope
    }
}
