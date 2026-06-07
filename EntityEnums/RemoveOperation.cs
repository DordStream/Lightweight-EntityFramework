using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public enum RemoveOperation
    {
        /// <summary>
        /// Delete an existing records in a table
        /// </summary>
        Record, 
        /// <summary>
        /// Drop an existing table in database
        /// </summary>
        DropTable,
      
        /// <summary>
        /// Delete all rows in a table without deleting the table
        /// </summary>
        AllRows,
        /// <summary>
        /// Remove primary key from the table
        /// </summary>
        PrimaryKey,
        /// <summary>
        /// Remove unique key from the table
        /// </summary>
        UniqueKey,
        Column
    }
}
