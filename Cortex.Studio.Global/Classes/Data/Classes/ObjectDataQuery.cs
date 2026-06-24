using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Studio.Global.Classes.Data.Classes
{
    public class ObjectDataQuery
    {
        public string WhereCondition { get; set; }
        public string SpecificColumns { get; set; }
        public string GroupBy { get; set; }
        public string OrderBy { get; set; }
        public string Aggregate { get; set; }

        // Construtor completo com parâmetros opcionais
        public ObjectDataQuery(
            string whereCondition = "",
            string orderBy = "",
            string groupBy = "",
            string specificColumns = "*",
            string aggregate = "")
        {
            WhereCondition = whereCondition;
            OrderBy = orderBy;
            GroupBy = groupBy;
            SpecificColumns = specificColumns;
            Aggregate = aggregate;
        }
    }
}
