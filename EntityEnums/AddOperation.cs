using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public enum AddOperation
    {
        /// <summary>
        /// Add the data into an already exist table
        /// </summary>
           Record,
           /// <summary>
           /// Create the data and add table if not exist
           /// </summary>
        CreateIfNotExistAndAdd,
         /// <summary>
         /// Create the data and add the table
         /// </summary>
         CreateAndAdd,
         /// <summary>
         /// Add primary key to the table
         /// </summary>
         PrimaryKey,
         /// <summary>
         /// Add unique key to the table
         /// </summary>
         UniqueKey,
          Column

    }
}
