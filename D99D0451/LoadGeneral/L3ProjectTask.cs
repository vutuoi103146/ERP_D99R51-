using Lemon3.Controls.DevExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Lemon3.LoadGeneral
{
    public class L3ProjectTask: L3ProjectTaskBase
    {
       
        public static void LoadProject(DependencyObject cControl)
        {
            LoadProject(cControl, false);
        }
        public static void LoadProject(DependencyObject cControl, bool bIsPercent)
        {
            LoadProject(cControl, bIsPercent, "", "");
        }
        public static void LoadProject(DependencyObject cControl, bool bIsPercent, string sFormID, string sFormPermission)
        {
            System.Data.DataTable dtSource = ReturnTable_ProjectID(bIsPercent, sFormID, sFormPermission);
            L3DataSource.LoadDataSource(cControl, dtSource);
        }

        public static void LoadTask(DependencyObject cControl)
        {
            System.Data.DataTable dtSource = null;
            LoadTask(cControl, ref dtSource);
        }
        public static void LoadTask(DependencyObject cControl, ref System.Data.DataTable dtSource)
        {
            LoadTask(cControl, ref dtSource,"%");
        }
        public static void LoadTask(DependencyObject cControl, ref System.Data.DataTable dtSource, string sProjectID)
        {
            LoadTask(cControl, ref dtSource, sProjectID, false);
        }
        public static void LoadTask(DependencyObject cControl, ref System.Data.DataTable dtSource,  string sProjectID, bool bIsPercent)
        {
            if (dtSource == null)
                dtSource =Lemon3.Data.L3SQLServer.ReturnDataTable(SQLStoreD54P9000(bIsPercent));
            System.Data.DataTable dtTaskID = null/* TODO Change to default(_) if this is not a reference type */;
            if (sProjectID == "%")
                dtTaskID = dtSource;
            else
            {
                string sFilter = "ProjectID = '%' or ProjectID=" +  Lemon3.Data.L3SQLClient.SQLString(sProjectID);
                dtTaskID = Lemon3.Functions.L3DataTable.ReturnTableFilter(dtSource, sFilter, true);
            }
            L3DataSource.LoadDataSource(cControl, dtTaskID);
        }
      
    }
}
