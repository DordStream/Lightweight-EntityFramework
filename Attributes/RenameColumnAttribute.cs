using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Attributes
{
    public class RenameColumnAttribute : ColumnActionAttribute
    {
        public string OldName { get; set; }
        public string NewName { get; set; }
        public RenameColumnAttribute(string oldname,string newname)
        {
            OldName = oldname;
            NewName = newname;
        }
    }
}
