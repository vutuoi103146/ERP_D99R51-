using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Serialization;
using DevExpress.Xpf.Grid;
using Lemon3;
using Lemon3.Controls.DevExp;
using Lemon3.Data;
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
    public partial class D99F6667 : L3Window
    {
        public Lemon3.Controls.DevExp.L3F12 L3F12 { get; set; }
       
        private SetNameBandUserControl _UCSetNameColumnBand = null;
        public string FILE_PATH {get;set;}
        public string FILE_PATH_RESTORE {get;set;}
        public bool bSaved { get; set; }

        private L3GridControl _tdbgOwner;
        public L3GridControl tdbgOwner
        {
            get
            {
                return _tdbgOwner;
            }
            set
            {
                _tdbgOwner = value;
            }
        }

        
        private string _FormID = "";
        public string FormID
        {
            get
            {
                return _FormID;
            }
            set
            {
                _FormID = value;
            }
        }

        private string _Mode = "";
        public string Mode
        {
            get
            {
                return _Mode;
            }
            set
            {
                _Mode = value;
            }
        }

        private bool _IsCreateColumn = false;
        public bool IsCreateColumn
        {
            get
            {
                return _IsCreateColumn;
            }
            set
            {
                _IsCreateColumn = value;
            }
        }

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

        public List<GridColumn> colAddNew { get; set; }
        string sColumnCurrent = "";

        public D99F6667()
        {
            InitializeComponent();
        }
               

        private void L3Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Cursor = Cursors.Wait;
            LoadLanguage();

            if (_IsCreateColumn == true) btnNewBand.Visibility = System.Windows.Visibility.Collapsed;

            ////if (File.Exists(L3F12.ReturnFileXML(_FormID, "XmlContentNew", FILE_PATH, _Mode)) || File.Exists(L3F12.ReturnFileXML(_FormID, "XmlContent", FILE_PATH, _Mode)))//if (File.Exists(FILE_PATH))
            if (File.Exists(L3F12.ReturnFileXML(_FormID, "XmlContentNew", FILE_PATH, _Mode)))//if (File.Exists(FILE_PATH))
            {
                tdbg.RestoreLayoutFromXml(FILE_PATH);
                HorizontalHeaderContentAlignment(tdbg);
                File.Delete(FILE_PATH);
                
                if (colAddNew!=null && colAddNew.Count > 0)//thêm cột mới từ design
                { 
                    for (int i = 0; i < colAddNew.Count; i++)
                    {
                        GridColumn column = new GridColumn();
                        column = colAddNew[i];
                        column.Visible = false;

                        if (tdbg.Bands.Count>0)
                            tdbg.Bands[0].Columns.Add(column);
                        else
                            tdbg.Columns.Add(column);
                    }
                }

            }
            else if (File.Exists(L3F12.ReturnFileXML(_FormID, "XmlContent", FILE_PATH_RESTORE, _Mode)))
            {
                tdbg.Columns.Clear();
                tdbg.RestoreLayoutFromXml(FILE_PATH_RESTORE);
                HorizontalHeaderContentAlignment(tdbg);
                File.Delete(FILE_PATH_RESTORE);
            }
            else
            {
                ////GetLayoutFromTdbgOwner();
            }
            EnableButton();
            this.Cursor = Cursors.Arrow;
        }
        private void L3Window_Closed(object sender, EventArgs e)
        {
            if (File.Exists(L3F12.ReturnFileXML(_FormID, "XmlContentNew", FILE_PATH, _Mode)))//if (File.Exists(FILE_PATH))
            {
                ////_tdbgOwner.IsUseOverlayHeaderByChildren = false;
                ////_tdbgOwner.Bands.Clear();
                ////_tdbgOwner.Columns.Clear();

                if (_IsCreateColumn == true)
                {
                    if (_tdbgOwner.Bands.Count > 0) _tdbgOwner.Bands.Clear();
                    if (_tdbgOwner.Columns.Count > 0) _tdbgOwner.Columns.Clear();

                    _tdbgOwner.RestoreLayoutFromXml(FILE_PATH);
                    HorizontalHeaderContentAlignment(_tdbgOwner);
                    L3F12.RestoreGridLayoutWithHeaders(FILE_PATH, _tdbgOwner);
                }
                else
                {
                    if (_tdbgOwner.Bands.Count > 0) _tdbgOwner.Bands.Clear();
                    if (_tdbgOwner.Columns.Count > 0) _tdbgOwner.Columns.Clear();

                    _tdbgOwner.RestoreLayoutFromXml(FILE_PATH);
                    HorizontalHeaderContentAlignment(_tdbgOwner);

                    L3F12.RestoreGridLayoutWithHeaders(FILE_PATH, _tdbgOwner);
                }

                File.Delete(FILE_PATH);
            }

            tdbg.IsUseOverlayHeaderByChildren = false;
            tdbg.Bands.Clear();
            tdbg.Columns.Clear();
        }

        private void LoadLanguage()
        {
            btnBandColumnHide.Content = Lemon3.Resources.L3Resource.rL3("Danh_sach_cot_nhom_an");
            btnNewBand.Content = Lemon3.Resources.L3Resource.rL3("Them_nhom_moiU");
            btnRenameBandColumn.Content = Lemon3.Resources.L3Resource.rL3("Doi_ten_nhom_cot");
            btnRestore.Content = Lemon3.Resources.L3Resource.rL3("Khoi_phuc");
            btnSave.Content = Lemon3.Resources.L3Resource.rL3("Luu");
            ////L3SimpleButton.SetImage(btnSave,null);
            btnSave.SetImage(ImageType.Save);
            SetImage(btnBandColumnHide, "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/GroupedList.png");
            SetImage(btnNewBand, "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/AddGroup.png");
            SetImage(btnRenameBandColumn, "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Rename.png");
            SetImage(btnRestore, "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Restore.png");

            mnsFixedLeft.Header = Lemon3.Resources.L3Resource.rL3("Co_dinh_cot_ben_trai");
            mnsFixedRight.Header = Lemon3.Resources.L3Resource.rL3("Co_dinh_cot_ben_phai");
            mnsFixedNone.Header = Lemon3.Resources.L3Resource.rL3("Bo_co_dinh_cot_hai_ben");
        }

        private void SetImage(L3SimpleButton btn, string Uri)
        {
            BitmapImage ico = new BitmapImage();
            ico.BeginInit();
            ico.UriSource = new Uri(Uri );
            ico.EndInit();
            btn.Glyph = ico;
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
                
                col.Width = ownCol.Width;
                ////col.MinWidth = ownCol.MinWidth;
                ////col.MaxWidth = ownCol.MaxWidth;
                ////col.Fixed = ownCol.Fixed;

                col.VisibleIndex = ownCol.VisibleIndex;
                col.Visible = ownCol.Visible;
                col.ShowInColumnChooser = ownCol.ShowInColumnChooser;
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
            if (D99D0041.D99C0008.MsgAsk(Lemon3.Resources.L3Resource.rL3("Ban_co_muon_them_nhom_moi_cho_giao_dien_cua_luoi_nay_khong"), System.Windows.Forms.MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.No)
                return;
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
            if (_BandChoose != null )
            {
                _BandChoose.OverlayHeaderByChildren = true;
            }
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (D99D0041.D99C0008.MsgAsk(Lemon3.Resources.L3Resource.rL3("Ban_co_muon_luu_giao_dien_luoi_nay_khong"), System.Windows.Forms.MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.No)
                return;
            this.Cursor = Cursors.Wait;

            if (tdbg.View.IsColumnChooserVisible == true)
                tdbg.View.HideColumnChooser();

            tdbg.SaveLayoutToXml(FILE_PATH);

            ////if (_IsCreateColumn == true) L3F12.AddHeaderToColumns(FILE_PATH, _tdbgOwner);
            L3F12.AddHeaderToColumns(FILE_PATH, _tdbgOwner);
           
            L3F12.SaveF12(_FormID, "XmlContentNew", FILE_PATH, _Mode);
            File.Delete(FILE_PATH);
            bSaved = true;
            D99D0041.D99C0008.MsgL3(Lemon3.Resources.L3Resource.rL3("Da_luu_giao_dien_cua_luoi_thanh_cong"));
            this.Cursor = Cursors.Arrow;
        }
        private void btnRestore_Click(object sender, RoutedEventArgs e)
        {
            if (D99D0041.D99C0008.MsgAsk(Lemon3.Resources.L3Resource.rL3("Ban_co_muon_khoi_phuc_giao_dien_goc_cua_luoi_nay_khong"), System.Windows.Forms.MessageBoxDefaultButton.Button2) == System.Windows.Forms.DialogResult.No)
                return;
            this.Cursor = Cursors.Wait;

            if (tdbg.View.IsColumnChooserVisible == true)
                tdbg.View.HideColumnChooser();

            if (File.Exists(L3F12.ReturnFileXML(_FormID, "XmlContent", FILE_PATH_RESTORE, _Mode)))//if (File.Exists(FILE_PATH_RESTORE))
            {
                tdbg.Bands.Clear();
                tdbg.Columns.Clear();
                //// Restore to layout original
                tdbg.RestoreLayoutFromXml(FILE_PATH_RESTORE);
                HorizontalHeaderContentAlignment(tdbg);
                               
                File.Delete(FILE_PATH_RESTORE);
                // Save layout original
                tdbg.SaveLayoutToXml(FILE_PATH);

                ////if (_IsCreateColumn == true) L3F12.AddHeaderToColumns(FILE_PATH, _tdbgOwner);
                L3F12.AddHeaderToColumns(FILE_PATH, _tdbgOwner);
               
                L3F12.SaveF12(_FormID, "XmlContentNew", FILE_PATH, _Mode);
                File.Delete(FILE_PATH);
                bSaved = true;
            }
            else
            {
                GetLayoutFromTdbgOwner();
            }
            sColumnCurrent= tdbg.CurrentColumn.FieldName;
            D99D0041.D99C0008.MsgL3(Lemon3.Resources.L3Resource.rL3("Da_khoi_phuc_giao_dien_goc_cua_luoi_thanh_cong"));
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
                //////margin.Top = 0 - _UCSetNameColumnBand.Height;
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


         void HorizontalHeaderContentAlignment(L3GridControl tdbgGrid)
        {
            foreach (GridColumn col in tdbgGrid.Columns)
            {
                col.HorizontalHeaderContentAlignment = HorizontalAlignment.Center;
            }
            BandHorizontalHeaderContentAlignment(tdbgGrid.Bands);
        }
         void BandHorizontalHeaderContentAlignment(IList<GridControlBand> bandCollection)
        {
            foreach (GridControlBand band in bandCollection)
            {
                band.HorizontalHeaderContentAlignment = HorizontalAlignment.Center;
                BandHorizontalHeaderContentAlignment(band.Bands);
            }
        }

        
        /// <summary>
        /// Kiểm tra các Band đã thiết lập Name hay chưa, nếu chưa thì ghi file log.
        /// Phục vụ cho xử lý ẩn hiện button F12
        /// </summary>
        /// <param name="bandCollection">Truyền tdbg.Bands</param>
        /// <returns></returns>
        public  bool IsHasBandName(IList<GridControlBand> bandCollection)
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
                if (_BandChoose == null )
                    btnOverlay.IsEnabled = false;
                else
                    btnOverlay.IsEnabled = true;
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

        private int GetIndex(int[] arrVIndex,int iValue)
        {
            int iIndex=-1;
            for (int i = 0; i < arrVIndex.Length; i++)
            {
                if (arrVIndex[i] == iValue) return i;
            }
            
            return iIndex;
        }

        //Cố định cột bên trái
        private void mnsFixedLeft_Click(object sender, RoutedEventArgs e)
        {
            if (sColumnCurrent == "")
            {
                D99D0041.D99C0008.MsgL3(Lemon3.Resources.L3Resource.rL3("Ban_chua_chon_cot_de_co_dinh"), D99D0041.L3MessageBoxIcon.Information);
                return;
            }

            int icolCur = tdbg.Columns.IndexOf(tdbg.Columns[sColumnCurrent]);// tdbg.Columns.IndexOf(tdbg.Columns[tdbg.CurrentColumn.FieldName]);
            if (icolCur == null || icolCur == -1 ) return;

            int[] arrVIndex = new int[tdbg.Columns.Count];
            arrVIndex = tdbg.Columns.Select(c => c.VisibleIndex).ToArray();

            if (arrVIndex.Length > 0)
            {
                int iVIndex = arrVIndex[icolCur];

                int iIndex = -1;
                if (iVIndex != null && iVIndex != -1)
                {
                    for (int i = 0; i <= iVIndex; i++)
                    {
                        iIndex = GetIndex(arrVIndex, i);
                        if (iIndex != -1) tdbg.Columns[iIndex].Fixed = FixedStyle.Left;

                    }
                }
            }

        }

        //Cố định cột bên phải
        private void mnsFixedRight_Click(object sender, RoutedEventArgs e)
        {
            if (sColumnCurrent == "")
            {
                D99D0041.D99C0008.MsgL3(Lemon3.Resources.L3Resource.rL3("Ban_chua_chon_cot_de_co_dinh"), D99D0041.L3MessageBoxIcon.Information);
                return;
            }
                
            int icolCur = tdbg.Columns.IndexOf(tdbg.Columns[sColumnCurrent]); //tdbg.Columns.IndexOf(tdbg.Columns[tdbg.CurrentColumn.FieldName]);
            if (icolCur == null || icolCur == -1) return;

            int[] arrVIndex = new int[tdbg.Columns.Count];
            arrVIndex = tdbg.Columns.Select(c => c.VisibleIndex).ToArray();

            if (arrVIndex.Length>0)
            {
                int iVIndex = arrVIndex[icolCur];
                int imaxIndexValue = arrVIndex.Max();

                int iIndex = -1;
                if (iVIndex != null && iVIndex != -1 && imaxIndexValue != null && imaxIndexValue != -1)
                {
                    for (int i = imaxIndexValue; i >= iVIndex; i--)
                    {
                        iIndex = GetIndex(arrVIndex, i);
                        if (iIndex != -1) tdbg.Columns[iIndex].Fixed = FixedStyle.Right;
                    }
                }
            }

        }

        //Bỏ cố định cột hai bên
        private void mnsFixedNone_Click(object sender, RoutedEventArgs e)
        {
            int[] arrVIndex = new int[tdbg.Columns.Count];
            arrVIndex = tdbg.Columns.Select(c => c.VisibleIndex).ToArray();

            for (int i = tdbg.Columns.Count - 1; i >= 0; i--)
            {
                tdbg.Columns[i].Fixed = FixedStyle.None;
            }

            if (arrVIndex.Length>0)
            {
                for (int i = 0; i < tdbg.Columns.Count; i++)
                {
                    tdbg.Columns[i].VisibleIndex = arrVIndex[i];
                }
            }
            
        }
                
        private void tdbgView_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var view = tdbgView;
            var hitInfo = view.CalcHitInfo(e.GetPosition(view));

            if (hitInfo != null && hitInfo.InColumnHeader == true && hitInfo.Column != null)
            {
                sColumnCurrent = hitInfo.Column.FieldName;
            }
        }


        

    }
}
