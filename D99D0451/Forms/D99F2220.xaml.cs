using DevExpress.Xpf.Grid;
using DevExpress.Xpf.PivotGrid;
using Lemon3.Controls.DevExp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lemon3.Forms
{
    /// <summary>
    /// Interaction logic for ShowInPivotGrid.xaml
    /// </summary>
    public partial class D99F2220 : L3Window
    {
        public D99F2220()
        {
            InitializeComponent();
        }

        private L3GridControl _TDBG;
        public L3GridControl TDBG
        {
            set { _TDBG = value; }
        }


        private void L3Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (_TDBG == null) return;
            if (_TDBG.ItemsSource == null) return;
            tdbpg.DataSource = _TDBG.ItemsSource;
            tdbpg.Fields.Clear();
            foreach (GridColumn col in _TDBG.Columns)
            {
                if (!col.Visible) continue;
                PivotGridField field = new PivotGridField();
                field.FieldName = col.FieldName;
                field.Area = FieldArea.FilterArea;
                if (col.Header != null) field.Caption = col.Header.ToString();
                if (col.EditSettings != null) field.CellFormat = col.EditSettings.DisplayFormat;
                tdbpg.Fields.Add(field);
            }
            L3Control.SetShortcutPopupMenu(PopupMenu1);
        }

        private void mnsExportToExcel_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            tdbpg.ExportExcel(L3.ApplicationSetup + @"\" + "PivotTable_Data.xlsx");
        }
    }
}
