using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Serialization;
using DevExpress.Xpf.Grid;
using Lemon3;
using Lemon3.Controls.DevExp;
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

namespace Lemon3.Forms.F12Function
{
    public partial class FunctionF12 : L3Window
    {
        L3GridControl _tdbgOwner;
        static string _FormName = "";
        static string FILE_PATH = "DxxFxxxx.xml";
        static string FILE_PATH_RESTORE = "DxxFxxxx.xml";
        private SetNameBandUserControl _UCSetNameColumnBand = null;

        private GridControlBand _BandChoose = null;
        public GridControlBand BandChoose
        {
            get { return _BandChoose; }
            set
            {
                _BandChoose = value;
                EnableButton();
            }
        }

        private GridColumn _ColumnChoose = null;
        public GridColumn ColumnChoose
        {
            get { return _ColumnChoose; }
            set
            {
                _ColumnChoose = value;
                EnableButton();
            }
        }


        private FunctionF12()
        {
            InitializeComponent();
        }







        private void L3Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            if (File.Exists(FILE_PATH))
            {
                tdbg.RestoreLayoutFromXml(FILE_PATH);
                HorizontalHeaderContentAlignment(tdbg);
            }
            else
            {
                GetLayoutFromTdbgOwner();
            }
            EnableButton();
            this.Cursor = Cursors.Arrow;
        }
        private void L3Window_Closed(object sender, EventArgs e)
        {
            if (File.Exists(FILE_PATH))
            {
                _tdbgOwner.RestoreLayoutFromXml(FILE_PATH);
                HorizontalHeaderContentAlignment(_tdbgOwner);
            }
        }

        private void ShowColumnChooser()
        {
            tdbg.View.ColumnChooserState = new DefaultColumnChooserState()
            {
                Location = new Point(0, 360)
            };
            tdbg.View.ShowColumnChooser();
        }
        private void AddNewBand()
        {
            InitializeUCSetNameColumnBand();
        }
        private void L3Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                btnBandColumnHide_Click(null, null);
            }
            else if (e.Key == Key.F2)
            {
                btnNewBand_Click(null, null);
            }
        }


        private void GetLayoutFromTdbgOwner()
        {
            // Remove all column
            tdbg.Columns.Clear();

            // Remove all Band
            tdbg.Bands.Clear();

            CreateBand(_tdbgOwner.Bands);
            CreateColumn();
        }

        void CreateBand(IList<GridControlBand> bandCollection, GridControlBand parentBand = null)
        {
            foreach (GridControlBand ownBand in bandCollection)
            {
                GridControlBand band = new GridControlBand();
                band.Name = ownBand.Name;
                band.Header = ownBand.Header;
                band.HorizontalHeaderContentAlignment = System.Windows.HorizontalAlignment.Center;
                band.OverlayHeaderByChildren = ownBand.OverlayHeaderByChildren;
                band.Visible = ownBand.Visible;

                foreach (GridColumn ownCol in ownBand.Columns)
                {
                    GridColumn col = new GridColumn();
                    col.Name = ownCol.Name;
                    col.FieldName = ownCol.FieldName;
                    col.Header = ownCol.Header;
                    col.HorizontalHeaderContentAlignment = System.Windows.HorizontalAlignment.Center;
                    col.Visible = ownCol.Visible;

                    band.Columns.Add(col);
                }

                if (ownBand.ParentBand == null)
                {
                    tdbg.Bands.Add(band);
                }
                else if (parentBand != null)
                {
                    parentBand.Bands.Add(band);
                }

                CreateBand(ownBand.Bands, band);
            }
        }
        void CreateColumn()
        {
            var colHasNotBand = _tdbgOwner.Columns.Where(w => w.ParentBand == null).Select(s => s).ToList();
            foreach (GridColumn ownCol in colHasNotBand)
            {
                GridColumn col = new GridColumn();
                col.Name = ownCol.Name;
                col.FieldName = ownCol.FieldName;
                col.Header = ownCol.Header;
                col.HorizontalHeaderContentAlignment = System.Windows.HorizontalAlignment.Center;
                col.Visible = ownCol.Visible;

                tdbg.Columns.Add(col);
            }
        }


        private void tdbg_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Chặn click band, column khi đang dổi tên
            if (_UCSetNameColumnBand != null && _UCSetNameColumnBand.Visibility == System.Windows.Visibility.Visible)
            {
                return;
            }

            TableViewHitInfo info = (tdbg.View as TableView).CalcHitInfo(e.OriginalSource as DependencyObject);
            if (info.InBandPanel)
            {
                _BandChoose = info.Band as GridControlBand;
                _ColumnChoose = null;
            }
            else if (info.InColumnPanel)
            {
                _BandChoose = null;
                _ColumnChoose = info.Column as GridColumn;
            }
            else
            {
                _BandChoose = null;
                _ColumnChoose = null;
            }

            EnableButton();
        }
        private void tdbg_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F3)
            {
                btnRenameBandColumn_Click(null, null);
            }
            else if (e.Key == Key.F4)
            {
                btnOverlay_Click(null, null);
            }
        }

        private void tdbgView_HiddenColumnChooser(object sender, RoutedEventArgs e)
        {
            EnableButton();
        }
        private void tdbgView_ShownColumnChooser(object sender, RoutedEventArgs e)
        {
            EnableButton(false);
        }


        private void btnBandColumnHide_Click(object sender, RoutedEventArgs e)
        {
            ShowColumnChooser();
        }
        private void btnNewBand_Click(object sender, RoutedEventArgs e)
        {
            AddNewBand();
        }
        private void btnRenameBandColumn_Click(object sender, RoutedEventArgs e)
        {
            if (_BandChoose != null)
            {
                InitializeUCSetNameColumnBand(true, false);
            }
            else if (_ColumnChoose != null)
            {
                InitializeUCSetNameColumnBand(false, true);
            }
        }
        private void btnOverlay_Click(object sender, RoutedEventArgs e)
        {
            if (_BandChoose != null)
            {
                _BandChoose.OverlayHeaderByChildren = true;
            }
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            tdbg.SaveLayoutToXml(FILE_PATH);
            this.Cursor = Cursors.Arrow;
        }
        private void btnRestore_Click(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            if (File.Exists(FILE_PATH_RESTORE))
            {
                tdbg.Bands.Clear();
                tdbg.Columns.Clear();
                // Restore to layout original
                tdbg.RestoreLayoutFromXml(FILE_PATH_RESTORE);
                HorizontalHeaderContentAlignment(tdbg);
                // Save layout original
                btnSave_Click(null, null);
            }
            else
            {
                GetLayoutFromTdbgOwner();
            }
            this.Cursor = Cursors.Arrow;
        }





        private void InitializeUCSetNameColumnBand(bool isRenameBand = false, bool isRenameColumn = false)
        {
            if (isRenameBand && isRenameColumn) return;
            if (_UCSetNameColumnBand == null)
            {
                _UCSetNameColumnBand = new SetNameBandUserControl();
                if (isRenameBand)
                {
                    _UCSetNameColumnBand.IsRenameBand = true;
                }
                else if (isRenameColumn)
                {
                    _UCSetNameColumnBand.IsRenameColumn = true;
                }

                mainGrid.Children.Add(_UCSetNameColumnBand);

                Thickness margin = _UCSetNameColumnBand.Margin;
                margin.Left = (this.Width - _UCSetNameColumnBand.Width) / 2 - 10;
                //margin.Top = 0 - _UCSetNameColumnBand.Height;
                margin.Right = margin.Left;
                _UCSetNameColumnBand.Margin = margin;
            }
            else
            {
                if (isRenameBand)
                {
                    _UCSetNameColumnBand.IsRenameBand = true;
                }
                else if (isRenameColumn)
                {
                    _UCSetNameColumnBand.IsRenameColumn = true;
                }
            }
            _UCSetNameColumnBand.Visibility = System.Windows.Visibility.Visible;
        }


        static void HorizontalHeaderContentAlignment(L3GridControl tdbgGrid)
        {
            foreach (GridColumn col in tdbgGrid.Columns)
            {
                col.HorizontalHeaderContentAlignment = HorizontalAlignment.Center;
            }
            BandHorizontalHeaderContentAlignment(tdbgGrid.Bands);
        }
        static void BandHorizontalHeaderContentAlignment(IList<GridControlBand> bandCollection)
        {
            foreach (GridControlBand band in bandCollection)
            {
                band.HorizontalHeaderContentAlignment = HorizontalAlignment.Center;
                BandHorizontalHeaderContentAlignment(band.Bands);
            }
        }



        /// <summary>
        /// Hiển thị cửa sổ F12 khi click button F12
        /// </summary>
        /// <param name="formName">Tên form hiện tại: DxxFxxxx</param>
        /// <param name="tdbgOwner">Lưới: tdbg</param>
        /// <param name="sOptionalDependencyValue">Tên tùy chọn cho file Restore giao diện lưới</param>
        public static void ShowF12(string formName, L3GridControl tdbgOwner, string sOptionalDependencyValue = "")
        {
            _FormName = formName;
            SetFILE_PATH(sOptionalDependencyValue);

            FunctionF12 frm = new FunctionF12();
            frm._tdbgOwner = tdbgOwner;
            frm.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            frm.ShowDialog();
        }
        static void SetFILE_PATH(string sOptionalDependencyValue)
        {
            FILE_PATH = String.Format("{0}_{1}_{2}.xml", _FormName, sOptionalDependencyValue, L3.UserID);
        }
        /// <summary>
        /// Lấy đường dẫn file 
        /// </summary>
        /// <param name="formName">Tên form hiện tại: DxxFxxxx</param>
        /// <param name="tdbgOwner">Lưới: tdbg</param>
        /// <param name="sOptionalDependencyValue">Tên tùy chọn cho file Restore giao diện lưới. sOptionalDependencyValue giống khi truyền BackupLayoutGridOriginal</param>
        public static string GetFILE_PATH(string sFormName, string sOptionalDependencyValue = "")
        {
            return String.Format("{0}_{1}_{2}.xml", sFormName, sOptionalDependencyValue, L3.UserID);
        }




        /// <summary>
        /// Sao lưu giao diện lưới mặc định ban đầu (khi người dùng chưa tác động)
        /// </summary>
        /// <param name="formName">Tên form hiện tại: DxxFxxxx</param>
        /// <param name="tdbgBackup">Lưới backup: tdbg</param>
        /// <param name="sOptionalDependencyValue">Tên tùy chọn cho file Restore giao diện lưới</param>
        public static void BackupLayoutGridOriginal(string formName, L3GridControl tdbgBackup, string sOptionalDependencyValue = "")
        {
            _FormName = formName;
            SetFILE_PATH_RESTORE(sOptionalDependencyValue);
            tdbgBackup.SaveLayoutToXml(FILE_PATH_RESTORE);
        }
        static void SetFILE_PATH_RESTORE(string sOptionalDependencyValue)
        {
            FILE_PATH_RESTORE = String.Format("{0}_{1}_Original_{2}.xml", _FormName, sOptionalDependencyValue, L3.UserID);
        }






        /// <summary>
        /// Khôi phục giao diện lưới mặc định ban đầu (khi người dùng chưa tác động)
        /// </summary>
        /// <param name="formName">Tên form hiện tại: DxxFxxxx</param>
        /// <param name="tdbgRestore">Lưới restore: tdbg</param>
        /// <param name="sOptionalDependencyValue">Tên tùy chọn cho file Restore giao diện lưới</param>
        public static void RestoreLayoutFromXml(string formName, L3GridControl tdbgRestore, string sOptionalDependencyValue = "")
        {
            _FormName = formName;
            SetFILE_PATH(sOptionalDependencyValue);
            if (File.Exists(FILE_PATH))
            {

                if (tdbgRestore.Columns.Count != 0)
                {
                    // If there are new columns set hide
                    List<string> lsNewCol = new List<string>();

                    foreach (GridColumn col in tdbgRestore.Columns)
                    {
                        col.Visible = false;
                    }
                    lsNewCol = tdbgRestore.Columns.Select(s => s.FieldName).ToList();

                    // Restore Layout
                    tdbgRestore.RestoreLayoutFromXml(FILE_PATH);
                    HorizontalHeaderContentAlignment(tdbgRestore);

                    // Remove column not in DataSource
                    if (tdbgRestore.Columns.Count != 0)
                    {
                        List<GridColumn> colRemove = tdbgRestore.Columns.Where(w => !lsNewCol.Contains(w.FieldName)).Select(s => s).ToList();
                        colRemove.ForEach(fe => tdbgRestore.Columns.Remove(fe));
                    }
                }
                else
                {
                    // Restore Layout
                    tdbgRestore.RestoreLayoutFromXml(FILE_PATH);
                    HorizontalHeaderContentAlignment(tdbgRestore);
                }

            }
        }

        /// <summary>
        /// Kiểm tra các Band đã thiết lập Name hay chưa, nếu chưa thì ghi file log.
        /// Phục vụ cho xử lý ẩn hiện button F12
        /// </summary>
        /// <param name="bandCollection">Truyền tdbg.Bands</param>
        /// <returns></returns>
        public static bool IsHasBandName(IList<GridControlBand> bandCollection)
        {
            List<GridControlBand> bandsOrder = bandCollection.OrderBy(ob => ob.VisibleIndex).ToList();
            foreach (GridControlBand ownBand in bandsOrder)
            {
                // Set name for band if name empty
                if (String.IsNullOrEmpty(ownBand.Name))
                {
                    Lemon3.IO.L3LogFile.WriteLogFile(String.Format("{0} chưa thiết lập BandName", ownBand.Header), "Log.log");
                    return false;
                }
                if (!IsHasBandName(ownBand.Bands))
                {
                    return false;
                }
            }
            return true;
        }


        private void EnableButton(bool IsEnabledAllButon = true)
        {
            if (IsEnabledAllButon)
            {
                btnBandColumnHide.IsEnabled = true;
                btnNewBand.IsEnabled = true;
                btnRestore.IsEnabled = true;
                btnSave.IsEnabled = true;

                // Button rename
                if (_BandChoose == null && _ColumnChoose == null)
                    btnRenameBandColumn.IsEnabled = false;
                else
                    btnRenameBandColumn.IsEnabled = true;
                // Button Overlay
                if (_BandChoose == null)
                    btnOverlay.IsEnabled = false;
                else
                    btnOverlay.IsEnabled = false;
            }
            else
            {
                btnBandColumnHide.IsEnabled = false;
                btnNewBand.IsEnabled = false;
                btnRenameBandColumn.IsEnabled = false;
                btnOverlay.IsEnabled = false;
                btnRestore.IsEnabled = false;
                btnSave.IsEnabled = false;
            }
        }


    }
}
