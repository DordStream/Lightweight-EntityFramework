using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
   public class NotNullAttribute : Attribute
    {
       
        public NotNullAttribute() { 
        }
    }
}
