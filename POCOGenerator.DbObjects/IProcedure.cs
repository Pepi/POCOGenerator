using System;
using System.Collections.Generic;
using System.Linq;

namespace POCOGenerator.DbObjects
{
    public interface IProcedure : IDbObjectTraverse, IDescription
    {
        List<IProcedureParameter> ProcedureParameters { get; set; }
        List<IProcedureColumn> ProcedureColumns { get; }

        List<List<IProcedureColumn>> ProcedureColumnsList { get; set; }

    }
}
