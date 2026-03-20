using Lemon3.Controls.DevExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using Lemon3;

namespace Lemon3.LoadGeneral
{
    public  class L3DivisionID: L3DivisionIDBase
    {
        public static void LoadDivisionID(DependencyObject tdbcDivisionID, string sModuleID, bool bG4 )
        {
            L3DataSource.LoadDataSource(tdbcDivisionID, ReturnTableDivisionID(sModuleID, bG4), L3.IsUniCode);
        }
        public static void LoadDivisionIDReport(DependencyObject tdbcDivisionID, string sModuleID, bool bG4)
        {
            L3DataSource.LoadDataSource(tdbcDivisionID, ReturnTableDivisionIDReport(sModuleID, bG4), L3.IsUniCode);
        }

        public static void LoadDivisionIDD09(DependencyObject tdbcDivisionID, string sModuleID, bool bG4)
        {
            L3DataSource.LoadDataSource(tdbcDivisionID, ReturnTableDivisionIDD09(sModuleID, bG4), L3.IsUniCode);
        }
        public static void LoadDivisionIDReportD09(DependencyObject tdbcDivisionID, string sModuleID, bool bG4)
        {
            L3DataSource.LoadDataSource(tdbcDivisionID, SQLDivisionIDReportD09(sModuleID, bG4), L3.IsUniCode);
        }
        public static void LoadDivisionIDALL(DependencyObject tdbcDivisionID, string sModuleID, bool bG4)
        {
            L3DataSource.LoadDataSource(tdbcDivisionID, ReturnTableDivisionIDAll(sModuleID, bG4), L3.IsUniCode);
        }
    }
}
