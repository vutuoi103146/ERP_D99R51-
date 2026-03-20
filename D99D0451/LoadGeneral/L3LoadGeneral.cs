using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.LoadGeneral
{
    public static class L3LoadGeneral
    {
        public static System.Data.DataTable ReturnTableUnitID(string sInventoryID, string sOrderby = "")
        {
            string sSQL = "";
            sSQL += "SELECT T1.UnitID,T2.UnitNameU as UnitName, IsNull(T1.ConversionFactor,1) As ConversionFactor, T1.Tolerance,T1.UseFormula,T1.Formula " + Environment.NewLine;
            sSQL += " FROM D07T0004 T1   WITH(NOLOCK)" + Environment.NewLine;
            sSQL += "INNER JOIN  D07T0005 T2  WITH(NOLOCK) ON  T1.UnitID=T2.UnitID" + Environment.NewLine;
            sSQL += "WHERE T1.Disabled=0 And T1.InventoryID=" + Lemon3.Data.L3SQLClient.SQLString(sInventoryID);
            if (sOrderby != "") sSQL += Environment.NewLine + "Order by " + sOrderby;
            return Lemon3.Data.L3SQLServer.ReturnDataTable(sSQL);
        }
    }
}
