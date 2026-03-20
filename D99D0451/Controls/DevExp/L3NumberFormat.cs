using DevExpress.Xpf.Editors;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace Lemon3.Controls.DevExp
{
    public static class L3NumberFormat
    {
        private static Type GetProviderDataDecimal(ref decimal dMin, ref decimal dMax, int iPrecision, int iScale)
        {
            var sTemp = "".PadRight(iPrecision, '9');
            if (iScale > 0)
                sTemp = sTemp.Insert(iPrecision - iScale, ".");
            dMin = -Convert.ToDecimal(sTemp);
            dMax = Convert.ToDecimal(sTemp);
            return typeof(decimal);
        }
        public static void InputNumber(string sNumberFormat, bool sign, bool showZero, int iPrecision, int iScale,
            params SpinEdit[] arrSpin)
        {
            decimal dMin = 0;
            decimal dMax = 0;
            var dMinMax = GetProviderDataDecimal(ref dMin, ref dMax, iPrecision, iScale);
            foreach (var item in arrSpin)
            {
                if (sign)
                {
                    item.MinValue = 0;
                }
                else
                {
                    item.MinValue = dMin;
                }
                item.MaxValue = dMax;
                item.DisplayFormatString = sNumberFormat;
                item.MaskType = MaskType.Numeric;
                item.Mask = sNumberFormat;
                item.MaskUseAsDisplayFormat = true;
                item.AllowNullInput =true;
                //if (showZero)
                //{
                //    item.KeyUp += item_KeyUp; //Tính năng này trên lưới Filter sẽ bị lỗi => Nhập 1 ký tự xong không nhập được nữa.
                //}
                item.ShowEditorButtons = false;
            }
        }

        static void item_KeyUp(object sender, KeyEventArgs e)
        {
            SpinEdit item = (SpinEdit)sender;
            if (L3ConvertType.L3String( item.EditValue) =="")
            {
                item.EditValue = 0;
            }
        }
    }
}
