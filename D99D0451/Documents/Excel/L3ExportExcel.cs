using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Lemon3.Documents.Excel
{
    public class L3ExportExcel : L3ExportExcelBase
    {
        public static DataTable CreateTableForExcelOnly(GridControl devGrid)
        {
            DataTable dtExcel = CreateTableForExportExcel();
            try
            {
                
                int i = 0;
                DataRow dtRow;
                string sDataType;
                foreach (GridColumn column in devGrid.Columns)
                {
                    if (!column.Visible || column.FieldName == "OrderNumABCXYZ") continue;
                    i += 1;
                    dtRow = dtExcel.NewRow();
                    dtRow[FieldName] = column.FieldName;
                    dtRow[Description] = column.Header;
                    dtRow[OrderNum] = i;
                    dtRow[OrderNo] = 0;
                    sDataType = column.FieldType.Name;
                    dtRow[DataType] = sDataType;
                    dtRow[NumberFormat] = 0;
                    dtRow[Format] = "";
                    dtRow[IsDateTime] = 0;
                    sDataType = sDataType.ToLower();
                    if (sDataType.Contains("int") || sDataType == "byte")
                    {
                        dtRow[DataType] = "N2";
                    }
                    else if (sDataType == "decimal" || sDataType == "double" || sDataType == "single")
                    {
                        dtRow[DataType] = "N";
                        if (sDataType == "decimal")
                        {
                            //string sFormat = column.EditSettings.DisplayFormat;
                            TextEditSettings textEdit = (TextEditSettings)column.EditSettings;
                            string sFormat = L3ConvertType.L3String(textEdit.Mask);

                            if (sFormat != null && !string.IsNullOrEmpty(sFormat))
                            {
                                if (sFormat.Contains("%") & sFormat.Contains("."))
                                {
                                    dtRow[DataType] = "0." + sFormat.Split('.')[1];
                                }
                                else if (sFormat.ToLower().Contains("p"))
                                {
                                    dtRow[DataType] = "Percent";
                                }
                                else if (sFormat.Contains("."))
                                {
                                    string[] arr = sFormat.Split(Convert.ToChar("."));
                                    dtRow[NumberFormat] = arr[arr.Length - 1].Length;
                                }
                                else if (sFormat.ToLower().Contains("n"))
                                {
                                    dtRow[NumberFormat] = sFormat.Substring(1, sFormat.Length - 1);
                                }
                            }
                        }
                    }
                    else if (sDataType == "datetime")
                    {
                        dtRow[DataType] = "D";
                        dtRow[IsDateTime] = 0;
                        if (column.EditSettings != null)
                        {
                            if (column.EditSettings.DisplayFormat.StartsWith("HH:ss")) dtRow[IsDateTime] = 2;
                            dtRow[Format] = column.EditSettings.DisplayFormat;
                        }
                        else
                        {
                            dtRow[Format] = "dd/MM/yyyy";
                        }
                    }
                    else
                    {
                        dtRow[DataType] = "S";
                    }
                    dtRow[NumberFormat] = L3ConvertType.L3String(dtRow[NumberFormat]).ToUpper();
                    dtRow[IsUsed] = 1;
                    dtRow[IsUnicode] = 0;
                    dtRow[IsSum] = 0;
                    if (column.HasTotalSummaries)
                    {
                        if (column.TotalSummaries[0].Item.SummaryType != DevExpress.Data.SummaryItemType.Count)
                        {
                            dtRow[IsSum] = 1;
                        }
                    }
                    dtRow[Obligatory] = false;
                    dtRow[Grouped] = 0;
                    dtRow[IsExport] = 0;
                    dtRow[DataWidth] = 0;
                    dtRow[FooterText] = column.TotalSummaryText;
                    dtRow[IsMerge] = 0;
                    dtRow[MergeRelative] = 0;
                    dtExcel.Rows.Add(dtRow);
                }
                
            }
            catch(Exception ex)
            {

            }
            return dtExcel;
        }
    }
}
