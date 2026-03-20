using Lemon3.Controls.DevExp;
using Lemon3.Resources;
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
    /// Interaction logic for D99D6665.xaml
    /// </summary>
    public partial class D99D6665 : L3Window
    {
        private bool _pressClosed = true;

        #region In - Out parameters

        private string _customReport = "";
        public string CustomReport
        {
            set
            {
                _customReport = value;
            }
        }

        private string _ModuleID = ""; //Truyền XX
        public string ModuleID
        {
            set
            {
                _ModuleID = value;
            }
        }

        private string _reportPath = "";
        public string ReportPath
        {
            get
            {
                return _reportPath;
            }
            set
            {
                _reportPath = value;
            }
        }

        private string _reportName = "";
        public string ReportName
        {
            get
            {
                return _reportName;
            }
            set
            {
                _reportName = value;
            }
        }

        private string _reportTitle;
        public string ReportTitle
        {
            get
            {
                return _reportTitle;
            }
            set
            {
                _reportTitle = value;
            }
        }

        private bool _printVNI = false;
        public bool PrintVNI
        {
            get
            {
                return _printVNI;
            }
        }

        private byte _reportLanguge = 0;
        public byte ReportLanguge
        {
            set
            {
                _reportLanguge = value;
            }
        }


        private DataTable _dtReport;
        public DataTable dtReport
        {
            set
            {
                _dtReport = value;
            }
        }

        private string _file = "rpt";
        public string file
        {
            get
            {
                return _file;
            }
        }
        private bool _bReadOnly = false;
        public bool bReadOnly
        {
            get
            {
                return _bReadOnly;
            }
        }

        #endregion


        public D99D6665()
        {
            InitializeComponent();
        }
        private void LoadLanguage()
        {
            this.Title = L3Resource.rL3("Chon_duong_dan_bao_caoF");
            lblReportID.Content = L3Resource.rL3("Mau_bao_cao"); //Mẫu báo cáo
            tdbcReportID.SetCaptionColumn("ReportID", L3Resource.rL3("Ma"));
            tdbcReportID.SetCaptionColumn("ReportID", L3Resource.rL3("Ten"));
            btnClose.SetImage(ImageType.Close);
            btnPrint.SetImage(ImageType.Print);
        }

        private void L3Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            LoadLanguage();

            L3DataSource.LoadDataSource(tdbcReportID, _dtReport);

            if (!string.IsNullOrEmpty(_customReport))
            {
                tdbcReportID.EditValue = _customReport;
            }
            else
            {
                tdbcReportID.SelectedIndex = 0;
            }
            this.Cursor = Cursors.Arrow;

        }

        private void tdbcReportID_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            if (tdbcReportID.ReturnValue() == "")
            {
                txtReportName.Text = "";
                lblPrefixReport.Content = "";
            }
            else
            {
                //txtReportName.Text = tdbcReportID.Columns("Title").Value.ToString
                txtReportName.Text = tdbcReportID.ReturnValue("ReportName");

                string FileExt = tdbcReportID.ReturnValue("FileExt");
                lblPrefixReport.Content = "." + (string.IsNullOrEmpty(FileExt) ? "rpt" : FileExt);
            }

        }


        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tdbcReportID.Text))
            {
                D99D0041.D99C0008.MsgNotYetChoose(L3Resource.rL3("Mau_bao_cao"));
                return;
            }

            _pressClosed = false;
            _reportName = tdbcReportID.Text;
            _reportTitle = txtReportName.Text;
            //  _prefixReport = lblPrefixReport.Text
            string FileExt = tdbcReportID.ReturnValue("FileExt");
            _file = string.IsNullOrEmpty(FileExt) ? "rpt" : FileExt;
            _bReadOnly = Lemon3.Functions.L3ConvertType.L3Bool(tdbcReportID.ReturnValue("ReadOnly"));
            if (tdbcReportID.ReturnValue("IsStandard") == "0") //gsApplicationSetup & "\XCustom\"
            {
                _reportPath = PathXCustom(FileExt);
            }
            _printVNI = false;
            this.Close();

        }

        public string PathXCustom(string FileExt)
        {
            string sRet = L3.ApplicationSetup + "\\XCustom\\";
            switch (FileExt.ToLower())
            {
                case "rpt":
                    break;
                default:
                    sRet = L3.ApplicationPath + "\\XCustom\\";
                    break;
            }
            return sRet;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_pressClosed)
            {
                _reportName = "";
            }

        }

        private void L3Window_Activated(object sender, EventArgs e)
        {
            tdbcReportID.Focus();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            _pressClosed = true;
            _reportName = "";
            _reportTitle = "";
            _file = "";
            _bReadOnly = false;
            _reportPath = "";
            _printVNI = false;
            this.Close();
        }
    }
}
