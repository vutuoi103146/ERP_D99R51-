using DevExpress.Xpf.Grid.LookUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Data;
using DevExpress.Xpf.Grid;
using System.Windows.Input;

namespace Lemon3.Controls.DevExp
{
   public class L3LookUpEditProcessNewValue
    {
        private bool _isInputNotList;
        public bool IsInputNotList
        {
            set
            {
                _isInputNotList = value;
  
            }
        }
        GridControl devGrid = null;
        Dictionary<string, GridColumn> dicColDependency = null;
        
        public L3LookUpEditProcessNewValue(bool _isInputNotList, GridControl devGrid, Dictionary<string, GridColumn> dicColDependency)
            : base()
        {
            this._isInputNotList = _isInputNotList;
            this.devGrid = devGrid;
            this.dicColDependency = dicColDependency;
        }

        public void ProcessNewValue(DependencyObject sender, DevExpress.Xpf.Editors.ProcessNewValueEventArgs e)
        {
            if (!_isInputNotList) return;
            LookUpEdit lookupEdit = (LookUpEdit)sender;
            DataTable dtSource = (DataTable)lookupEdit.ItemsSource;
            string sValueNember = lookupEdit.ValueMember;
            string sDisplayNember = lookupEdit.DisplayMember;
            DataRow drow = dtSource.NewRow();

            try
            {
                drow[lookupEdit.ValueMember] = e.DisplayText;
            }
            catch (Exception) { }

            try
            {
                drow[lookupEdit.DisplayMember] = e.DisplayText;
            }
            catch (Exception) { }
            
            var item = lookupEdit.GetGridControl();
            
            foreach (GridColumn col in item.Columns)
            {
                try
                {
                    if (dtSource.Columns.Contains(col.FieldName) && col.Visible)
                    {
                        drow[col.FieldName] = e.DisplayText;
                    }
                }
                catch (Exception)
                {
                    continue;
                }

            }
            if (dicColDependency != null)
            {
                foreach (var i in dicColDependency)
                {
                    if (dtSource.Columns.Contains(i.Key))
                    {
                        Object obj = devGrid.GetFocusedRow();
                        if (obj == null) return;
                        DataRowView row = (DataRowView)obj;
                        drow[i.Key] = row[((GridColumn)i.Value).FieldName];
                    }
                }
            }
            dtSource.Rows.Add(drow);
        }
    }
}
