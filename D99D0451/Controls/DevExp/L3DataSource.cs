using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid.LookUp;
using System.Windows;
using DevExpress.Xpf.Editors.Settings;

namespace Lemon3.Controls.DevExp
{
    public class L3DataSource
    {
        public static void LoadDataSource(DependencyObject cControl, string sSQL)
        {
            LoadDataSource(cControl, sSQL, true);
        }
        public static void LoadDataSource(DependencyObject cControl, DataTable dtData)
        {
            LoadDataSource(cControl, dtData, true);
        }

        public static void LoadDataSource(DependencyObject cControl, string sSQL, bool bUseUnicode)
        {
            if (cControl == null) return;
            LoadDataSource(cControl, Lemon3.Data.L3SQLServer.ReturnDataTable(sSQL), bUseUnicode);
        }
        public static void LoadDataSource(DependencyObject cControl, DataTable dtData, bool bUseUnicode)
        {
            if (cControl is LookUpEdit)
            {
                LookUpEdit tdbc = (LookUpEdit)cControl;
                tdbc.AutoPopulateColumns = false;
                tdbc.ItemsSource = dtData;
                var set = new L3SetCaptionColumn(tdbc, null); //Bổ sung tìm kiếm có chứa.
            }
            else if (cControl is GridControl)
            {
                GridControl tdbg = (GridControl)cControl;
                tdbg.ItemsSource = dtData;
               
                if (tdbg is L3GridControl)
                {
                    L3GridControl l3Grid = (L3GridControl)tdbg;
                    l3Grid.SetDefaultFilterChangeGrid();
                }
            }
            else if (cControl is LookUpEditSettings)
            {
                LookUpEditSettings tdbg = (LookUpEditSettings)cControl;
                tdbg.AutoPopulateColumns = false;
                tdbg.ItemsSource = dtData;
            }
        }
    }
}
