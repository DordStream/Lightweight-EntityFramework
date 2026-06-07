using BcwebtonTechnologies.EntityFramework.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public class ForeignKeyAttribute : KeyAttribute
    {
        public bool IsObject { get; set; } = true;
       public string TypeName { get; set; }

    }
}
