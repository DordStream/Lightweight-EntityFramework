using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Attributes
{

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class DataTypeAttribute : Attribute
    {
        public DbType Type { get; set; }

    }
}
