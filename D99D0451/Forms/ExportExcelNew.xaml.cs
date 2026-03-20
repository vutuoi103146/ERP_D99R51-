using D99D0041;
using DevExpress.Spreadsheet;
using Lemon3.Controls.DevExp;
using Lemon3.Data;
using Lemon3.Functions;
using Lemon3.Resources;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
    /// Interaction logic for ExportExcel.xaml
    /// </summary>
    public partial class ExportExcelNew : L3Window
    {
        #region Property
        private string _ExportTypeID = "";
        public string ExportTypeID
        {
            set { _ExportTypeID = value; }
        }

        private string _ModuleID = "";
        public string ModuleID
        {
            set { _ModuleID = value; }
        }

        private string _FormID = "";
        public string FormID
        {
            set { _FormID = value; }
        }


        private string _FilePathExcelData = "";
        public string FilePathExcelData
        {
            set { _FilePathExcelData = value; }
        }

        private L3GridControl _Tdbg = null;
        public L3GridControl Tdbg
        {
            set { _Tdbg = value; }
        }
        #endregion


        DataTable _dtSheet = null;


        #region Form
        public ExportExcelNew()
        {
            InitializeComponent();
        }

        private void L3Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            LoadLanguage();
            LoadFormat();
            LoadTdbc();
            LoadData();
            this.Cursor = Cursors.Arrow;
        }
        #endregion


        #region Load
        void LoadLanguage()
        {
            this.Title = L3Resource.rL3("Xuat_ExcelU");

            tab1.Header = L3Resource.rL3("Thong_tin_chungU");
            lblDisplayColumn.Content = L3Resource.rL3("Cot_hien_thi");
            lblDisplayRow.Content = L3Resource.rL3("Dong_hien_thi");
            chkIsCaption.Content = L3Resource.rL3("Hien_thi_tieu_de_cot");
            lblDefaultFolder.Content = L3Resource.rL3("File_excel_mau");

            btnExportExcel.Content = L3Resource.rL3("Xuat_ExcelU");
            btnClose.Content = L3Resource.rL3("Dong_U");
        }

        void LoadFormat()
        {
            cneDisplayRow.InputNumber288("n0", false, false);
            cneDisplayRow.MinValue = 1;
        }

        void LoadTdbc()
        {
            _dtSheet = new DataTable();
            _dtSheet.Columns.Add("Name");

            L3DataSource.LoadDataSource(tdbcSheet, _dtSheet);
        }

        void LoadData()
        {
            string sSQL = "SELECT	ModuleID , FormID , DisplayColumn, DisplayRow, Path, SheetExcel, ExportTypeID" + Environment.NewLine
                + "	FROM	D91T2223 T WITH (NOLOCK)" + Environment.NewLine
                + "	WHERE	ModuleID =" + L3SQLClient.SQLString(_ModuleID) + " AND FormID = " + L3SQLClient.SQLString(_FormID) + " AND ExportTypeID = " + L3SQLClient.SQLString(_ExportTypeID);

            DataTable dtTemp = L3SQLServer.ReturnDataTable(sSQL);
            if (dtTemp.Rows.Count == 0)
            {
                tdbcSheet.Visibility = lblSheet.Visibility = System.Windows.Visibility.Hidden;
                return;
            }
            DataRow dr = dtTemp.Rows[0];
            txtDisplayColumn.EditValue = dr["DisplayColumn"];
            cneDisplayRow.EditValue = dr["DisplayRow"];

            txtFileSample.EditValue = dr["Path"];
            if (dr["SheetExcel"].ToString() == "") // Xuất nhiều Sheet
            {
                tdbcSheet.Visibility = lblSheet.Visibility = System.Windows.Visibility.Hidden;
            }
            else
                LoadcmbSheets(dr["SheetExcel"]);

            if (txtDisplayColumn.Text == "") txtDisplayColumn.Text = "A";
            if (cneDisplayRow.Text == "" || cneDisplayRow.Text == "0") cneDisplayRow.EditValue = 1;
        }

        private void LoadcmbSheets(object sDefault = null)
        {
            try
            {
                if (txtFileSample.Tag != null && txtFileSample.Tag.ToString() == txtFileSample.Text)
                    return;
                txtFileSample.Tag = txtFileSample.Text;
                tdbcSheet.SelectedIndex = -1;
                _dtSheet.Clear();

                tdbcSheet.Visibility = !String.IsNullOrEmpty(txtFileSample.Text) ? System.Windows.Visibility.Visible : System.Windows.Visibility.Hidden;
                lblSheet.Visibility = tdbcSheet.Visibility;

                if (txtFileSample.Text != "")
                    if (!File.Exists(txtFileSample.Text))
                    {
                        D99C0008.MsgL3("Not exist file Excel: " + txtFileSample.Text);
                        return;
                    }

                Workbook oWorkbook = new Workbook();
                if (!oWorkbook.LoadDocument(txtFileSample.Text)) return;

                try
                {
                    foreach (Worksheet ews in oWorkbook.Worksheets)
                    {
                        DataRow drNew = _dtSheet.NewRow();
                        drNew["Name"] = ews.Name;
                        _dtSheet.Rows.Add(drNew);
                    }
                }
                catch { }

                if (L3ConvertType.L3String(sDefault) != "")
                {
                    if (_dtSheet.Select("Name = " + L3SQLClient.SQLString(sDefault)).Length >= 1)
                        tdbcSheet.Text = sDefault.ToString();
                    else
                        tdbcSheet.SelectedIndex = 0;
                }
                else
                    tdbcSheet.SelectedIndex = 0;

                oWorkbook.Dispose();
            }
            catch (Exception ex)
            {
                D99C0008.MsgL3("Error: " + ex.Message);
            }
        }
        #endregion


        #region Button
        private void btnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (!AllowExport()) return;

            if (string.IsNullOrEmpty(txtDisplayColumn.Text)) txtDisplayColumn.Text = "A";
            if (string.IsNullOrEmpty(cneDisplayRow.Text))
                cneDisplayRow.EditValue = 1;
            else if (L3ConvertType.L3Int(cneDisplayRow.Text) < 1)
                cneDisplayRow.EditValue = 1;


            // Xuất file trực tiếp
            if (txtFileSample.Text == "" || tdbcSheet.Text == "")
                _Tdbg.ExportToXlsx(_FilePathExcelData.Replace("_Temp.xlsx", ".xlsx"), chkIsCaption.IsChecked.Value, true);
            else // Xuất file thông qua file mẫu
            {
                // Tạo file xuất trực tiếp
                _Tdbg.ExportToXlsx(_FilePathExcelData, chkIsCaption.IsChecked.Value, false);
                MergeDataToFile();
            }
        }

        private bool AllowExport()
        {
            if (txtFileSample.Text.Trim() != "" && !File.Exists(txtFileSample.Text))
            {
                D99C0008.MsgL3("Not exist file Excel: " + txtFileSample.Text);
                txtFileSample.Focus();
                return false;
            }
            if (txtDisplayColumn.Text.Trim() == "")
            {
                D99C0008.MsgNotYetEnter(lblDisplayColumn.Content.ToString());
                txtDisplayColumn.Focus();
                return false;
            }
            if (cneDisplayRow.Text.Trim() == "")
            {
                D99C0008.MsgNotYetEnter(lblDisplayRow.Content.ToString());
                cneDisplayRow.Focus();
                return false;
            }
            if (tdbcSheet.Visibility == System.Windows.Visibility.Visible && tdbcSheet.Text.Trim() == "")
            {
                D99C0008.MsgNotYetEnter("Sheet");
                tdbcSheet.Focus();
                return false;
            }
            return true;
        }

        void MergeDataToFile()
        {
            if (!File.Exists(_FilePathExcelData)) return;

            // Đọc file excel đã export
            DevExpress.Spreadsheet.Workbook wbSource = new DevExpress.Spreadsheet.Workbook();
            if (!wbSource.LoadDocument(_FilePathExcelData)) return;

            try
            {
                Worksheet sheetSource = wbSource.Worksheets[0];

                // Vùng dữ liệu
                int rowCount = sheetSource.Cells.CurrentRegion.RowCount;
                int columnCount = sheetSource.Cells.CurrentRegion.ColumnCount;

                // Copy file mẫu
                string destFilePath = "";
                if (txtFileSample.Text.ToLower().EndsWith(".xlsx"))
                    destFilePath = L3.ApplicationSetup + @"\Temp\WPFExportExcelNew.xlsx";
                else if (txtFileSample.Text.ToLower().EndsWith(".xls"))
                    destFilePath = L3.ApplicationSetup + @"\Temp\WPFExportExcelNew.xls";

                File.Copy(txtFileSample.Text, destFilePath, true);

                // Merge dữ liệu vào file có sẵn
                DevExpress.Spreadsheet.Workbook wbDest = new DevExpress.Spreadsheet.Workbook();
                wbDest.LoadDocument(destFilePath);

                DevExpress.Spreadsheet.Worksheet sheetDest = wbDest.Worksheets[tdbcSheet.Text];

                int indexColStart = sheetDest.Columns[txtDisplayColumn.Text].Index;
                int indexRowStart = L3ConvertType.L3Int(cneDisplayRow.EditValue) - 1;

                wbDest.BeginUpdate();
                // Chừa sẵn dòng trống
                sheetDest.Rows.Insert(indexRowStart, rowCount);
                sheetDest.Range.FromLTRB(indexColStart, indexRowStart, indexColStart + columnCount, indexRowStart + rowCount).CopyFrom(sheetSource.GetDataRange(), PasteSpecial.All);
                wbDest.EndUpdate();

                // Lưu file
                wbDest.SaveDocument(destFilePath, DocumentFormat.Xlsx);
                string outputFile = _FilePathExcelData.Replace("_Temp.xlsx", ".xlsx");
                File.Copy(destFilePath, outputFile, true);
                File.Delete(destFilePath);

                System.Diagnostics.Process.Start(outputFile);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }




        private void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog file = new System.Windows.Forms.OpenFileDialog();
            file.Filter = "Excel File (*.xls;*.xlsx)|*.xls;*.xlsx";
            if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtFileSample.Text = file.FileName;
                tdbcSheet.IsEnabled = true;
            }

            LoadcmbSheets();
            if (txtDisplayColumn.Text == "") txtDisplayColumn.Text = "A";
            if (cneDisplayRow.Text == "") cneDisplayRow.EditValue = 1;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        #endregion


        #region Other control
        private void txtDefaultFolder_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            LoadcmbSheets();
        }
        #endregion

    }
}
