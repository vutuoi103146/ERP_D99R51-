using DevExpress.Xpf.PivotGrid;
using DevExpress.XtraPivotGrid.Localization;
using DevExpress.XtraPrinting;
using Lemon3.Forms;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lemon3.Controls.DevExp
{
    public class L3PivotGridControl : PivotGridControl
    {
        public L3PivotGridControl() { PivotGridLocalizer.Active = new CustomPivotGridLocalizer(); }

        public static void ShowWindowPivotTable(System.Windows.Controls.Page page, L3GridControl tdbg)
        {
            D99F2220 form = new D99F2220();
            form.TDBG = tdbg;
            form.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            form.ShowDialog();
        }
        public void ExportExcel(string filePath )
        {
            try
            {
                XlsxExportOptions optionEx = new XlsxExportOptions();
                optionEx.ShowGridLines = true;
                optionEx.TextExportMode = TextExportMode.Text;
                optionEx.FitToPrintedPageWidth = false;
                optionEx.TextExportMode = TextExportMode.Value;
                this.ExportToXlsx(filePath, optionEx);
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                Lemon3.IO.L3LogFile.WriteLogFile("Error: " + filePath + Environment.NewLine + ex.Message);
            }
        }

        class CustomPivotGridLocalizer : PivotGridLocalizer
        {
            public override string GetLocalizedString(PivotGridStringId id)
            {
                String sRet = "";
                if (L3.Language == EnumLanguage.Vietnamese)
                {
                    switch (id)
                    {
                        case PivotGridStringId.RowHeadersCustomization:
                            sRet = "Thả các dòng vào đây";
                            break;
                        case PivotGridStringId.ColumnHeadersCustomization:
                            sRet = "Thả các cột vào đây";
                            break;
                        case PivotGridStringId.DataHeadersCustomization:
                            sRet = "Thả các trường dữ liệu vào đây";
                            break;
                        case PivotGridStringId.FilterHeadersCustomization:
                            sRet = "Thả các dữ liệu lọc vào đây";
                            break;
                        case PivotGridStringId.GrandTotal:
                            sRet = "Tổng cộng";
                            break;
                        default:
                            sRet = base.GetLocalizedString(id);
                            break;
                    }
                }
                else
                {
                    sRet = base.GetLocalizedString(id);
                }
                return sRet;
            }
        }
    }
}
