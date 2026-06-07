using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.DependancyService
{
    public class DbEntityConfiguration<T> where T: ApplicationContext
    {
        public DbEntityConfiguration() { }
        public DbEntityConfiguration(IServiceCollection services,DatabaseOptions? databaseOptions)
            {
            
            EntityConfiguration(services,databaseOptions);

        }

        public void EntityConfiguration(IServiceCollection services,DatabaseOptions? databaseOptions) 
        {
           
           services.AddDbContext<T>(optionsAction =>
            {
                string assemblyName = typeof(T).Assembly.GetName().Name;
                if (databaseOptions != null)
                {
                    optionsAction.UseSqlServer(databaseOptions.ConnectionString ?? (databaseOptions.ConnectionStringBuilder?.BuildConnectionString() ?? ""), option => { option.MigrationsAssembly(assemblyName); });
                }
                else
                {
                    throw new Exception("the DatabaseOption is not configured. add DatabaseOption to the service collection");
                }
               
            }, ServiceLifetime.Transient);
        }

    }
}
