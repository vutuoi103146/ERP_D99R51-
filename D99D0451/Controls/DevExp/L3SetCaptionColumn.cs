using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.LookUp;

namespace Lemon3.Controls.DevExp
{
    class L3SetCaptionColumn
    {
        Dictionary<string, string> dicColumns;
        public L3SetCaptionColumn(LookUpEdit lookUpEdit, Dictionary<string,string> dicColumns  ) : base()
        {
            this.dicColumns = dicColumns;
            lookUpEdit.PopupOpened += tdbcEmployeeID_PopupOpened;
        //    lookUpEdit.PopupClosing += lookUpEdit_PopupClosing;
        }

        void lookUpEdit_PopupClosing(object sender, DevExpress.Xpf.Editors.ClosePopupEventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            GridControl gridcontrol = look.GetGridControl();
            if (gridcontrol != null)
            {
                gridcontrol.FilterString = "";
            }
        }

        private void tdbcEmployeeID_PopupOpened(object sender, RoutedEventArgs e)
        {
            LookUpEdit look = (LookUpEdit)sender;
            GridControl gridcontrol = look.GetGridControl();
            GridColumn column;
            if (dicColumns != null)
            {
                foreach (var item in dicColumns)
                {
                    column = gridcontrol.Columns[item.Key];
                    if (column != null) column.Header = item.Value;
                }
            }
            try
            {
                foreach (GridColumn col in gridcontrol.Columns)
                {
                    col.AutoFilterCriteria = DevExpress.Data.Filtering.Helpers.ClauseType.Contains;
                }
            }
            catch(Exception)
            {

            }
           
        }
    }
}
