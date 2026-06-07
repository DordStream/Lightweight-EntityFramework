using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    [AttributeUsage(AttributeTargets.Property,AllowMultiple = true)]
    public class ColumnAttribute : Attribute
    {
        public string Name { get; set; }
        public ColumnAttribute(string name)
        {
            Name = name;
        }
    }
}
