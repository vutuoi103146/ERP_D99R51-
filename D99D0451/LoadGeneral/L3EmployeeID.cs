using Lemon3.Controls.DevExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Lemon3.LoadGeneral
{
    public class L3EmployeeID : L3EmployeeIDBase
    {
        public static void LoadCreateBy (DependencyObject tdbcCreateByID )
        {
            L3DataSource.LoadDataSource(tdbcCreateByID, ReturnTableCreateBy());
        }
        public static void LoadCreateBy(DependencyObject tdbcCreateByID, string sValueEdit)
        {
            L3DataSource.LoadDataSource(tdbcCreateByID, ReturnTableCreateBy("", sValueEdit));
        }
        public static void GetTextCreateBy(L3LookUpEdit tdbc)
        {

            tdbc.EditValue = L3.CreateBy;
            if (!string.IsNullOrEmpty(tdbc.ReturnValue(tdbc.ValueMember)))
            {
                //If gbLockL3UserID Then tdbc.ReadOnly = (tdbc.SelectedValue.ToString <> "")
                if (L3.IsLockL3UserID)
                {
                    // Không dùng hàm ReadOnlyControl do ko biết có màu bắt buộc nhập hay không?
                    if (tdbc.EditValue !=null)
                    {
                        tdbc.IsReadOnly = true;
                        tdbc.IsTabStop = false;
                    }
                    else
                    {
                        tdbc.IsReadOnly = false;
                        tdbc.IsTabStop = true;
                    }
                }
            }
            else
            {
                tdbc.Text = "";
            }
        }
    }
}
