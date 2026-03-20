using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.LookUp;
using Lemon3.Controls.DevExp;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Lemon3.LoadFN
{
    public class L3SpecificationID : L3SpecificationIDBase
    {
        private bool[] gbArrSpecVisiable = new bool[10];
        public void LoadDropDownSpecification(L3GridControl devGrid, GridColumn COL_Spec01ID, bool bAddNew, ref DataTable dt)
        {
            if (dt == null) dt =  ReturnTableSpecification(bAddNew, L3.IsUniCode);
            int iIndex = devGrid.Columns.IndexOf(COL_Spec01ID);
            if ( devGrid.Columns[iIndex].EditSettings is LookUpEditSettings)
            {
                LookUpEditSettings lookUpEditSetting;
                GridColumn column;
                for (int i = 0; i < 10; i++)
                {
                    column = devGrid.Columns[iIndex + i];
                    if (column == null) continue;
                    lookUpEditSetting = (LookUpEditSettings)column.EditSettings;
                    if (L3ConvertType.L3Bool(devGrid.Columns[iIndex + i].Tag))
                    {
                        L3DataSource.LoadDataSource(lookUpEditSetting, L3DataTable.ReturnTableFilter(dt, String.Format("SpecTypeID= '{0:00}' or SpecTypeID='+'", i + 1)),L3.IsUniCode);
                    }
                }
            }
        }
        public bool LoadSpecificationCaption(L3GridControl devGrid, GridColumn COL_Spec01ID, bool IsVisibleColumn, ref DataTable dt)
        {
            bool bUseSpec = false;
            if (dt == null) dt = ReturnTableSpecCaption(L3.IsUniCode);
            int iIndex = devGrid.Columns.IndexOf(COL_Spec01ID);
            int i = 0;
            bool bDisabled = false;

            if (dt.Rows.Count > 0)
            {
                for (i = 0; i <= 9; i++)
                {
                    devGrid.Columns[iIndex].Header = dt.Rows[i]["Caption"];
                    bDisabled = (L3ConvertType.L3Bool(dt.Rows[i]["Disabled"]));
                    devGrid.Columns[iIndex].Tag = !bDisabled;

                    gbArrSpecVisiable[i] =! bDisabled;
                    if (!bUseSpec && ! bDisabled)
                    {
                        bUseSpec = true;
                    }
                    //devGrid.Splits(Split).DisplayColumns(iIndex).HeadingStyle.Font = FontUnicode(bUnicode, devGrid.Splits(Split).DisplayColumns(iIndex).HeadingStyle.Font.Style);
                    if (IsVisibleColumn)
                    {
                        devGrid.Columns[iIndex].Visible =! bDisabled;
                    }

                    iIndex += 1;
                }
            }
            return bUseSpec;
        }


    }
}
