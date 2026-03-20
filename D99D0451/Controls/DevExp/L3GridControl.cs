using DevExpress.Xpf.Core.ConditionalFormatting;
using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid;
using Lemon3.Data;
using Lemon3.Functions;
using Lemon3.Resources;
using Lemon3.Styles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using DevExpress.Data.Filtering.Helpers;
using DevExpress.XtraPrinting;
using DevExpress.Xpf.Printing;
using DevExpress.Data.Filtering;
using System.Windows.Threading;
using System.Windows.Input;
using Lemon3.Templates;
using System.Windows.Forms.Integration;
using Lemon3.Forms;
using DevExpress.Xpf.Editors;
namespace Lemon3.Controls.DevExp
{
    /// <summary>
    /// Control lưới cho Lemon3 sử dụng WPF + Dev Express
    /// </summary>
    public class L3GridControl : GridControl
    {
        public L3GridControl()
        {

            this.ItemsSourceChanged += L3GridControl_ItemsSourceChanged;
            this.CopyingToClipboard += L3GridControl_CopyingToClipboard;
            this.PreviewMouseLeftButtonDown += L3GridControl_PreviewMouseLeftButtonDown;
        }

        protected override void OnLoaded(object sender, RoutedEventArgs e)
        {
            base.OnLoaded(sender, e);
            if (View is TableView)
            {
                var tableView = View as TableView;
                //tableView.PrintColumnHeaderStyle = Lemon3.Styles.L3Styles.GetStyle("printColumnHeaderStyle");
                //tableView.PrintBandHeaderStyle = Lemon3.Styles.L3Styles.GetStyle("printColumnHeaderStyle");
                //tableView.PrintCellStyle = Lemon3.Styles.L3Styles.GetStyle("printCellStyle");
                Style sltDesignCol = tableView.PrintColumnHeaderStyle;
                Style sltDesignBand = tableView.PrintBandHeaderStyle;

                Style sltLemon3H = Lemon3.Styles.L3Styles.GetStyle("printColumnHeaderStyle");
                try
                {
                    if (sltDesignCol != null)
                    {
                        foreach (var item in sltDesignCol.Setters)
                        {
                            sltLemon3H.Setters.Add(item);
                        }
                    }
                }
                catch (Exception)
                {

                }
                tableView.PrintColumnHeaderStyle = sltLemon3H;

                Style sltLemon3B = Lemon3.Styles.L3Styles.GetStyle("printColumnHeaderStyle");

                try
                {
                    if (sltDesignBand != null)
                    {
                        foreach (var item in sltDesignBand.Setters)
                        {
                            sltLemon3B.Setters.Add(item);
                        }
                    }
                }
                catch (Exception)
                {

                }
                tableView.PrintBandHeaderStyle = sltLemon3B;
                tableView.PrintCellStyle = Lemon3.Styles.L3Styles.GetStyle("printCellStyle");
            }
        }

        void L3GridControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        void L3GridControl_ItemsSourceChanged(object sender, ItemsSourceChangedEventArgs e)
        {
            try
            {
                new L3GridControlTrigger().GridFormat(this);
            }
            catch (Exception ex)
            {
                Lemon3.IO.L3LogFile.WriteLogFile("Lỗi Style Excel: " + ex.Message);
            }
        }
        private void L3GridControl_CopyingToClipboard(object sender, DevExpress.Xpf.Grid.CopyingToClipboardEventArgs e)
        {
            try
            {
                //if (this.SelectionMode == MultiSelectMode.Row || this.SelectionMode == MultiSelectMode.None)
                //{
                Clipboard.Clear();
                Clipboard.SetText(L3ConvertType.L3String(this.GetFocusedRowCellDisplayText(this.CurrentColumn as GridColumn)), TextDataFormat.UnicodeText);
                e.Handled = true;
                //}
            }
            catch (Exception) { }
        }

        private bool _isAllowDelete = false;
        public bool IsAllowDelete
        {
            set
            {
                _isAllowDelete = value;
            }
            get
            {
                return _isAllowDelete;
            }
        }
        private bool _isAllowF8 = false;
        public bool IsAllowF8
        {
            set
            {
                _isAllowF8 = value;
            }
            get
            {
                return _isAllowF8;
            }
        }

        private bool _isAllowFilter = true;
        public bool IsAllowFilter
        {
            set
            {
                _isAllowFilter = value;
            }
            get
            {
                return _isAllowFilter;
            }
        }

        private bool _IsUseOverlayHeaderByChildren = false;
        public bool IsUseOverlayHeaderByChildren
        {
            set
            {
                _IsUseOverlayHeaderByChildren = value;
            }
            get
            {
                return _IsUseOverlayHeaderByChildren;
            }
        }

        public void InputPercent(string sCustomFormat, bool sign, bool showZero, int iPrecision, int iScale, params GridColumn[] gridColumn)
        {
            InputNumber(sCustomFormat, sign, showZero, iPrecision, iScale, gridColumn);
        }

        public void InputPercent(bool sign, bool showZero, int iPrecision, int iScale, params GridColumn[] gridColumn)
        {
            InputPercent("p2", sign, showZero, iPrecision, iScale, gridColumn);
        }

        public string NumberFormat(GridColumn column)
        {
            TextEditSettings textEdit = (TextEditSettings)column.EditSettings;
            return textEdit.Mask;
        }
        public void InputNumber(string sCustomFormat, bool sign, bool showZero, int iPrecision, int iScale, params GridColumn[] gridColumn)
        {
            foreach (var column in gridColumn)
            {
                var textEditSettings = new L3SpinEditSettings(column, sCustomFormat, sign, showZero, iPrecision, iScale);
                textEditSettings.AllowSpinOnMouseWheel = false;
                column.EditSettings = textEditSettings;
            }
        }
        public double CallSumVisibleRow(GridColumn column)
        {
            if (column == null) return 0;
            double dSum = 0;
            int iRowHandle = 0;
            for (int i = 0; i < this.VisibleRowCount; i++)
            {
                iRowHandle = this.GetRowHandleByVisibleIndex(i);
                if (iRowHandle == GridControl.NewItemRowHandle && iRowHandle != this.View.FocusedRowHandle) continue; //Lưới có dòng thêm mới nhưng chưa nhập, đi sửa dòng khác.
                dSum += L3ConvertType.Number(this.GetCellValue(iRowHandle, column));
            }
            return dSum;
        }

        public void InputNumber288(string sCustomFormat, bool sign, bool showZero, params GridColumn[] gridColumn)
        {
            InputNumber(sCustomFormat, sign, showZero, 28, 8, gridColumn);
        }

        public void InputDate(params GridColumn[] gridColumn)
        {
            InputDate("dd/MM/yyyy", gridColumn);
        }

        public void InputDate(string DisplayFormat, bool bAllowDefaultButton, params GridColumn[] gridColumn)
        {
            foreach (var column in gridColumn)
            {
                var editSetting = new DateEditSettings();
                editSetting.MaskType = DevExpress.Xpf.Editors.MaskType.DateTimeAdvancingCaret;
                editSetting.Mask = DisplayFormat;
                editSetting.DisplayFormat = DisplayFormat;
                editSetting.MaskUseAsDisplayFormat = true;
                column.EditSettings = editSetting;
                editSetting.AllowDefaultButton = bAllowDefaultButton;
                editSetting.HorizontalContentAlignment = EditSettingsHorizontalAlignment.Center;
            }
        }
        public void InputDate(string DisplayFormat, params GridColumn[] gridColumn)
        {
            InputDate(DisplayFormat, true, gridColumn);
        }

        /// <summary>
        /// Hàm set mặc định những thuộc tính cho TableView GridControl.
        /// </summary>
        /// <param name="tableView"></param>
        private void SetDefaultGridControl(TableView tableView)
        {
            if (tableView == null) return;
            tableView.ExtendScrollBarToFixedColumns = false;
            tableView.BestFitMode = DevExpress.Xpf.Core.BestFitMode.AllRows;
            tableView.AllowPerPixelScrolling = true;
        }

        private void SetDefaultGridControl(TreeListView tableView)
        {
            if (tableView == null) return;
            tableView.ExtendScrollBarToFixedColumns = false;
            tableView.BestFitMode = DevExpress.Xpf.Core.BestFitMode.AllRows;
            tableView.AllowPerPixelScrolling = true;
        }

        public DataTable ReturnDataTableFilter
        {
            get
            {
                DataTable dtGrid = (DataTable)this.ItemsSource;
                string filterString = "";
                try
                {
                    CriteriaOperator op = this.FilterCriteria;
                    filterString = CriteriaToWhereClauseHelper.GetDataSetWhere(op);
                    dtGrid = dtGrid.Copy();
                    dtGrid.DefaultView.RowFilter = filterString;
                }
                catch (Exception ex)
                {
                    Lemon3.IO.L3LogFile.WriteLogFile(String.Format("{0} {1}", filterString, ex.Message));
                    throw new Exception("Lỗi: " + ex.Message);
                }
                return dtGrid.DefaultView.ToTable();
            }
        }
        private GridColumn COL_OrderNum = null;
        public void UpdateColumnOrderNum(GridColumn gridColumn)
        {
            try
            {
                for (int iRow = 0; iRow < this.VisibleRowCount; iRow++)
                {
                    this.SetCellValue(iRow, gridColumn, iRow + 1);
                }
                if (this.View.FocusedRowHandle < 0)
                {
                    this.SetFocusedRowCellValue(gridColumn, this.VisibleRowCount);
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void SetColumnOrderNum(GridColumn colOrderNum)
        {
            //if (colOrderNum.FieldName =="" ) 
            colOrderNum.FieldName = "OrderNumABCXYZ";
            colOrderNum.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            TextEditSettings editSetting = (TextEditSettings)colOrderNum.EditSettings;
            if (editSetting == null) editSetting = new TextEditSettings();
            editSetting.MaskType = DevExpress.Xpf.Editors.MaskType.Numeric;
            editSetting.Mask = "n0";
            editSetting.DisplayFormat = "n0";
            editSetting.MaskUseAsDisplayFormat = true;
            colOrderNum.EditSettings = editSetting;
            editSetting.HorizontalContentAlignment = EditSettingsHorizontalAlignment.Center;
            COL_OrderNum = colOrderNum;
            //colOrderNum.CellTemplate = L3HelpDataTemplate.GetDataTemplate("GridColumnOderNum");
            this.CustomUnboundColumnData += L3GridControl_CustomUnboundColumnData;
        }

        void L3GridControl_CustomUnboundColumnData(object sender, GridColumnDataEventArgs e)
        {
            if (COL_OrderNum == null) return;

            if (e.Column == COL_OrderNum)
            {
                e.Value = this.GetRowVisibleIndexByHandle(this.GetRowHandleByListIndex((e.ListSourceRowIndex))) + 1;
            }
        }
        public void SetColorAndEventByCreateDymamic()
        {
            try
            {
                if (View is TableView)
                {
                    var tableView = View as TableView;
                    var sBackColor = L3.Grid_Back_Color.Split(';');
                    tableView.RowMinHeight = L3.Grid_Row_Height; // Chiều cao dòng lấy từ thiết lập cá nhân
                    tableView.UseEvenRowBackground = true;
                    tableView.EvenRowBackground = L3Styles.ConvertStringToSolidColorBrush(sBackColor[0]);
                    tableView.AlternateRowBackground = L3Styles.ConvertStringToSolidColorBrush(sBackColor[1]);
                    SetDefaultGridControl(tableView);
                    tableView.CellMerge += tableView_CellMerge;
                    tableView.ShowingEditor += tableView_ShowingEditor;
                    tableView.FilterEditorCreated += tableView_FilterEditorCreated;
                    this.CustomColumnDisplayText += L3GridControl_CustomColumnDisplayText;
                    tableView.MouseLeftButtonDown += tableView_MouseLeftButtonDown;
                    this.StartGrouping += L3GridControl_StartGrouping;
                }
                else if (View is TreeListView)
                {
                    TreeListView tableView = View as TreeListView;
                    var sBackColor = L3.Grid_Back_Color.Split(';');
                    tableView.RowMinHeight = L3.Grid_Row_Height; // Chiều cao dòng lấy từ thiết lập cá nhân
                    tableView.UseEvenRowBackground = true;
                    tableView.EvenRowBackground = L3Styles.ConvertStringToSolidColorBrush(sBackColor[0]);
                    tableView.AlternateRowBackground = L3Styles.ConvertStringToSolidColorBrush(sBackColor[1]);
                    SetDefaultGridControl(tableView);
                    tableView.ShowingEditor += tableView_ShowingEditor;
                    tableView.FilterEditorCreated += tableView_FilterEditorCreated;
                    this.CustomColumnDisplayText += L3GridControl_CustomColumnDisplayText;
                    tableView.MouseLeftButtonDown += tableView_MouseLeftButtonDown;
                    this.StartGrouping += L3GridControl_StartGrouping;
                }
                View.FilterRowDelay = 2000;
            }
            catch (Exception)
            {
            }
        }

        void tableView_CellMerge(object sender, CellMergeEventArgs e)
        {
            GridColumn gcl = e.Column;
            if (gcl == null) return;
            try
            {

                if (gcl.EditSettings is ImageEditSettings && e.Column.AllowCellMerge == true) // Là cột hình ảnh và có merge cell
                {

                    if (e.CellValue1 == System.DBNull.Value || e.CellValue2 == System.DBNull.Value) return;
                    string sFieldNameCompare = gcl.FieldName + "_MergeCompare"; //Cột này phải tồn tại để so sánh
                    //string sFieldNameCompare ="InventoryID"; //Cột này phải tồn tại để so sánh

                    //ID 295587: LEANHVU đổi thuật toán so sánh vì PIC dạng byte so sánh chậm => Treo màn hình
                    e.Merge = (this.GetCellDisplayText(e.RowHandle1, sFieldNameCompare) == this.GetCellDisplayText(e.RowHandle2, sFieldNameCompare));
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                //Lemon3.IO.L3LogFile.WriteLogFile("MergeCompare: Error Merge Cell: " + ex.Message);
                if (gcl.EditSettings is ImageEditSettings && e.Column.AllowCellMerge == true) // Là cột hình ảnh và có merge cell
                {
                    if (e.CellValue1 == System.DBNull.Value || e.CellValue2 == System.DBNull.Value) return;
                    byte[] text1 = (byte[])e.CellValue1;
                    byte[] text2 = (byte[])e.CellValue2;
                    if (text1.Length <= 0 || text2.Length <= 0)
                        return;
                    e.Merge = ByteArrayCompare(text1, text2);
                    e.Handled = true;
                }
            }
        }
        private bool ByteArrayCompare(byte[] a1, byte[] a2)
        {
            return System.Collections.StructuralComparisons.StructuralEqualityComparer.Equals(a1, a2);
        }

        void tableView_ShowingEditor(object sender, DevExpress.Xpf.Grid.TreeList.TreeListShowingEditorEventArgs e)
        {
            TreeListView tbv = (TreeListView)sender;
            BaseEditSettings edit = e.Column.EditSettings;
            if (edit != null && e.Column.ReadOnly)
            {
                if (edit is DateEditSettings)
                {
                    ((DateEditSettings)edit).AllowDefaultButton = false;
                }
            }
        }

        void L3GridControl_StartGrouping(object sender, RoutedEventArgs e)
        {
            try
            {
                if (View is TableView)
                {
                    TableView tableView = View as TableView;
                    tableView.GroupSummaryDisplayMode = GroupSummaryDisplayMode.AlignByColumns;
                    // Kiểm tra có footer mới thiết lập sum group
                    foreach (GridSummaryItem gsi in TotalSummary)
                    {
                        IEnumerable<GridSummaryItem> groupSummaryWhereSelect = GroupSummary.Where<GridSummaryItem>(w => w != null && w.FieldName == gsi.FieldName).Select(s => s);
                        if (groupSummaryWhereSelect.Count() <= 0)
                        {
                            GridSummaryItem gsiNew = new GridSummaryItem();
                            gsiNew.FieldName = gsi.FieldName;
                            gsiNew.SummaryType = gsi.SummaryType;
                            gsiNew.DisplayFormat = gsi.DisplayFormat;
                            GroupSummary.Add(gsiNew);
                        }
                        else
                        {
                            GridSummaryItem gsiUpdate = groupSummaryWhereSelect.ElementAt(0);
                            gsiUpdate.DisplayFormat = gsi.DisplayFormat;
                        }
                    }
                }
            }
            catch
            {

            }

        }
        void tableView_FilterEditorCreated(object sender, FilterEditorEventArgs e)
        {
            try
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        ElementHost.EnableModelessKeyboardInterop(DevExpress.Xpf.Core.Native.LayoutHelper.FindLayoutOrVisualParentObject<Window>(e.FilterControl));
                    }
                    catch
                    {

                    }

                }), DispatcherPriority.Render);
            }
            catch (Exception ex)
            {

            }
        }

        void tableView_ShowingEditor(object sender, ShowingEditorEventArgs e)
        {
            TableView tbv = (TableView)sender;
            BaseEditSettings edit = e.Column.EditSettings;
            if (edit != null && e.Column.ReadOnly)
            {
                if (edit is DateEditSettings)
                {
                    ((DateEditSettings)edit).AllowDefaultButton = false;
                }
            }
        }
        public override void EndInit()
        {
            base.EndInit();
            SetColorAndEventByCreateDymamic();
        }

        void tableView_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            View.ShowEditor(true);
        }

        public void SetDefaultGridControlInput()
        {
            if (View is TableView)
            {
                var tableView = View as TableView;
                tableView.AllowSorting = false;
                tableView.IsColumnMenuEnabled = false;
                tableView.FixedLineWidth = 1;
                tableView.ShowGroupPanel = false;
                tableView.AllowEditing = true;
                tableView.NewItemRowPosition = NewItemRowPosition.Bottom;
                this._isAllowDelete = true;
                this.SelectionMode = MultiSelectMode.Cell;
                tableView.CellStyle = Lemon3.Styles.L3Styles.GetStyle("L3LightweightCellEditor");
                //tableView.PrintColumnHeaderStyle = Lemon3.Styles.L3Styles.GetStyle("printColumnHeaderStyle");
                foreach (GridColumn gcl in this.Columns)
                {
                    gcl.AllowColumnFiltering = DevExpress.Utils.DefaultBoolean.False;
                }

            }

        }

        public void Focus(GridColumn column, int Row)
        {
            L3Control.Focus(this); // Điền tên control cần focus
            Dispatcher.BeginInvoke((Action)(() =>
            {
                this.View.FocusedRowHandle = Row;
                this.CurrentColumn = column;
                this.View.ShowEditor(true);
            }), DispatcherPriority.Render);
        }

        public void SetDefaultGridControlInquiry()
        {
            if (View is TableView)
            {
                var tableView = View as TableView;
                tableView.AllowSorting = true;
                tableView.IsColumnMenuEnabled = true;
                tableView.FixedLineWidth = 1;
                tableView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
                tableView.ShowGroupPanel = true;
                tableView.AllowEditing = false;
                tableView.NewItemRowPosition = NewItemRowPosition.None;
                //tableView.PrintColumnHeaderStyle = Lemon3.Styles.L3Styles.GetStyle("printColumnHeaderStyle");
                //tableView.ShowCriteriaInAutoFilterRow = true;
                tableView.ShowAutoFilterRow = true;
                this._isAllowDelete = false;
                this.SelectionMode = MultiSelectMode.Row;
            }
            else if (View is TreeListView)
            {
                TreeListView tableView = View as TreeListView;
                tableView.AllowSorting = true;
                tableView.IsColumnMenuEnabled = true;
                tableView.FixedLineWidth = 1;
                tableView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
                tableView.AllowEditing = false;
                tableView.ShowAutoFilterRow = true;
                this._isAllowDelete = false;
                this.SelectionMode = MultiSelectMode.Row;
            }
        }
        public bool CheckDoubleClickInRow(MouseButtonEventArgs e)
        {
            if (!(this.View is TableView)) return true;
            // Bắt phải click vào dòng
            TableViewHitInfo info = ((TableView)this.View).CalcHitInfo(e.OriginalSource as DependencyObject);
            if (!info.InRow)
                return false;

            if (this.SelectedItems.Count == 0)
                return false;

            if (this.VisibleRowCount <= 0)// || tdbg.FilterActive)
                return false;
            return true;
        }
        void L3GridControl_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.DisplayText == "" && e.Value != null)
                e.DisplayText = e.Value.ToString();
        }

        private bool IsSet = false;
        private NewItemRowPosition NewItemRowPositionDesign;


        public void NewRowProcess(TableView view, DataTable dtGrid, int iRow)
        {
            if (IsSet == false)
            {
                NewItemRowPositionDesign = view.NewItemRowPosition;
                IsSet = true;
            }
            view.NewItemRowPosition = NewItemRowPosition.None;
            if (dtGrid.Rows.Count == dtGrid.DefaultView.Count)
            {
                view.NewItemRowPosition = NewItemRowPositionDesign;
                if (dtGrid.Rows.Count - 1 >= iRow && iRow >= 0)
                    view.FocusedRowHandle = iRow;
                else
                    view.FocusedRowHandle = dtGrid.Rows.Count - 1;
            }
        }

        public void ListAll()
        {
            this.FilterString = "";
        }
        //protected override get
        public object GetCellValueExt(int rowHandle, GridColumn column)
        {
            if (column == null) return null;
            return this.GetCellValue(rowHandle, column);
        }
        protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            try
            {
                if (e.Key == System.Windows.Input.Key.Enter)
                {
                    var edit = View.ActiveEditor;
                    if (edit == null)
                    {
                        if (this.View.FocusedRowHandle >= 0 || this.View.FocusedRowHandle == GridControl.AutoFilterRowHandle)
                        {
                            View.MoveNextCell();
                            View.ShowEditor(true);
                        }
                    }
                    else
                    {
                        if (View.ActiveEditor is DevExpress.Xpf.Grid.LookUp.LookUpEdit)
                        {
                            var lookup = (DevExpress.Xpf.Grid.LookUp.LookUpEdit)View.ActiveEditor;
                            if (!lookup.IsPopupOpen && this.View.FocusedRowHandle >= 0)
                            {
                                View.MoveNextCell();
                                View.ShowEditor(true);
                            }
                        }
                        else if (View.ActiveEditor is TextEdit)
                        {
                            TextEdit txt = (TextEdit)View.ActiveEditor;
                            if (txt == null) NextCell();
                            if (txt.TextWrapping == TextWrapping.Wrap && txt.AcceptsReturn && this.View.FocusedRowHandle != GridControl.AutoFilterRowHandle) return;
                            NextCell();

                        }
                        else
                        {
                            NextCell();
                        }
                    }
                }
                else if (_isAllowDelete && View.AllowEditing && e.Key == System.Windows.Input.Key.Delete && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                {
                    if (this.ItemsSource == null) return;
                    if (View.FocusedRowHandle < 0) return;
                    //TableViewHitInfo info = (this.View as TableView).CalcHitInfo(e.OriginalSource as DependencyObject);
                    //if (info.HitTest != TableViewHitTest.RowIndicator) return;

                    //if (View.ActiveEditor != null || View.ActiveEditor.IsEditorActive) return; //LEANHVU: Fix lỗi không xóa dòng khi đang nhập -> Delete.
                    if (View is TableView)
                    {
                        TableView tableView = (TableView)View;
                        tableView.DeleteRow(tableView.FocusedRowHandle);
                        e.Handled = true;
                        this.RefreshData();
                        if (COL_OrderNum != null)
                        {
                            try
                            {
                                for (int i = 1; i <= this.VisibleRowCount; i++)
                                {
                                    this.SetCellValue(i - 1, COL_OrderNum, i);
                                }
                            }
                            catch (Exception) { }

                        }
                    }
                }
                //27/05/2025: LEANHVU bổ sung khi User chọn tất cả các cột và bấm Delete thì xóa dòng đó.
                else if (_isAllowDelete && this.SelectionMode == MultiSelectMode.Cell &&  View.AllowEditing && e.Key == System.Windows.Input.Key.Delete)
                {
                    if (this.ItemsSource == null) return;
                    if (View.FocusedRowHandle < 0) return;
                    if (View is TableView)
                    {

                        TableView tableView = (TableView)View;
                        int focusedRowHandle = tableView.FocusedRowHandle;
                        if (focusedRowHandle < 0) return;
                        var selectedCells = tableView.GetSelectedCells();
                        int cellCountInRow = tableView.VisibleColumns.Count;
                        int selectedCellsInRow = selectedCells.Count(c => c.RowHandle == focusedRowHandle);

                        if (selectedCellsInRow == cellCountInRow)
                        {
                            tableView.DeleteRow(tableView.FocusedRowHandle);
                            e.Handled = true;
                            this.RefreshData();
                            if (COL_OrderNum != null)
                            {
                                try
                                {
                                    for (int i = 1; i <= this.VisibleRowCount; i++)
                                    {
                                        this.SetCellValue(i - 1, COL_OrderNum, i);
                                    }
                                }
                                catch (Exception) { }
                            }
                        }
                    }
                }
                else if (_isAllowF8 && View.AllowEditing && e.Key == System.Windows.Input.Key.F8)
                {
                    {
                        TableView tableView = (TableView)View;
                        if (this.VisibleRowCount < 1 || this.View.FocusedRowHandle == 0) return;
                        for (int i = tableView.FocusedColumn.VisibleIndex; i <= tableView.VisibleColumns.Count; i++)
                        {

                            string sValue = "";
                            string sFieldName = "";
                            sFieldName = tableView.VisibleColumns[i].Name;
                            string[] sField = sFieldName.Split('_');

                            sValue = L3ConvertType.L3String(this.GetCellValue(tableView.FocusedRowHandle - 1, sField[1]));
                            if (sValue != "")
                            {
                                for (int j = 0; j < this.Columns.Count; j++)
                                {
                                    if (this.Columns[j].Name == sFieldName)
                                        this.SetCellValue(tableView.FocusedRowHandle, this.Columns[j].FieldName, sValue);
                                }
                            }
                        }

                    }
                }

                //else if (e.KeyboardDevice.Modifiers.HasFlag(ModifierKeys.Control) && e.Key == Key.A) //Disable CTrl +A: Select ALL.
                //{
                //    e.Handled = true; 
                //}
            }
            catch (Exception)
            {
            }
            finally
            {
                base.OnPreviewKeyDown(e);
            }
        }
        //private override key
        private void NextCell()
        {
            if (this.View.FocusedRowHandle >= 0 || this.View.FocusedRowHandle == GridControl.AutoFilterRowHandle)
            {
                View.MoveNextCell();
                View.ShowEditor(true);
            }
        }
        public const string CST_VisibleRowCount = "VisibleRowCount";
        public void LockCoumns(bool bLock, params GridColumn[] columns)
        {
            if (columns == null) return;
            foreach (var column in columns)
            {
                column.ReadOnly = bLock;
            }
        }

        public static void SetBackColorObligatory(params GridColumn[] columns)
        {
            if (columns == null) return;
            Style style = null;
            foreach (var clm in columns)
            {
                if (clm == null) continue;
                style = clm.CellStyle;
                if (style == null)
                    style = new Style();
                try
                {
                    style.TargetType = typeof(LightweightCellEditor);
                    style.Setters.Add(new Setter(LightweightCellEditor.BackgroundProperty, L3Styles.ConvertColorToSolidColorBrush(L3.Color_BackColorObliratory)));
                }

                catch (Exception)
                {
                }

                clm.CellStyle = style;
            }
        }
        private void AddFooterText(GridColumn column, DevExpress.Data.SummaryItemType type, string sFormat, string sFieldNameSum)
        {
            try
            {
                foreach (GridSummaryItem item in TotalSummary)
                {
                    if (item.FieldName == sFieldNameSum && item.SummaryType == type)
                    {
                        TotalSummary.Remove(item);
                        break;
                    }
                }
                GridSummaryItem totalSummary = new GridSummaryItem();
                totalSummary.SummaryType = type;
                totalSummary.FieldName = sFieldNameSum;
                totalSummary.ShowInColumn = column.FieldName;
                totalSummary.DisplayFormat = sFormat;
                TotalSummary.Add(totalSummary);
            }
            catch (Exception ex)
            {
                Lemon3.IO.L3LogFile.WriteLogFile(ex.Message);
            }
        }
        public int ReturnVisibleRowCount
        {
            get
            {
                int gridRowCount = this.VisibleRowCount;
                if (this.View is TableView)
                {
                    TableView tbl = (TableView)this.View;
                    if (tbl.NewItemRowPosition != NewItemRowPosition.None) gridRowCount -= 1;
                }
                return gridRowCount;
            }
        }
        public void FooterTextSum(GridColumn column)
        {
            FooterTextSum(column, true);
        }
        public void FooterTextSum(GridColumn column, bool bAppend)
        {
            FooterTextSum(column, bAppend, column.FieldName);
        }
        public void FooterTextSum(GridColumn column, bool bAppend, string sFieldNameSum)
        {
            View.ShowTotalSummary = true;
            if (!bAppend && TotalSummary != null) TotalSummary.Clear();
            AddFooterText(column, DevExpress.Data.SummaryItemType.Sum, string.Format("{{0:{0}}}", ((TextEditSettings)column.EditSettings).Mask), sFieldNameSum);
        }
        public void FooterText(GridColumn[] CountColumns, GridColumn[] TotalColumns, bool bAppend)
        {
            View.ShowTotalSummary = true;
            if (!bAppend && TotalSummary != null) TotalSummary.Clear();
            if (CountColumns != null)
            {
                foreach (var column in CountColumns)
                {
                    AddFooterText(column, DevExpress.Data.SummaryItemType.Count, "( {0:n0} )", column.FieldName);
                }
            }
            if (TotalColumns != null)
            {
                foreach (var column in TotalColumns)
                {
                    AddFooterText(column, DevExpress.Data.SummaryItemType.Sum, string.Format("{{0:{0}}}", ((TextEditSettings)column.EditSettings).Mask), column.FieldName);
                }
            }
        }


        private Format GetFormatLock()
        {
            return new Format()
            {
                Background = new SolidColorBrush(Colors.Gainsboro)
            };
        }

        public void LockCell(string sExpression, GridColumn[] columns)
        {
            var format = GetFormatLock();
            foreach (var clm in columns)
                LockRowAndCell(sExpression, clm, format);
        }

        public void LockRow(string sExpression)
        {
            foreach (GridColumn clm in this.Columns)
            {
                LockRowAndCell(sExpression, clm, null);
            }
        }
        public void WrapColumn(GridColumn column)
        {
            TextEditSettings txtES = new TextEditSettings();
            txtES.TextWrapping = System.Windows.TextWrapping.Wrap;
            txtES.AcceptsReturn = true;
            column.EditSettings = txtES;
        }
        private void LockRowAndCell(string sExpression, GridColumn column, Format format)
        {
            if (!(View is TableView)) return;
            if (sExpression == "") return;
            if (format == null) format = GetFormatLock();
            var formatCondition = new FormatCondition()
            {
                Expression = sExpression,
                Format = format,
                IsEnabled = true,
                Fixed = true,
            };
            if (column != null) formatCondition.FieldName = column.FieldName;
            ((TableView)View).FormatConditions.Add(formatCondition);
        }

        public void SetCellValueRowFocused(GridColumn column, object value)
        {
            this.SetCellValue(this.View.FocusedRowHandle, column, value);
        }
        public void SetDefaultFilterChangeGrid()
        {
            if (_isAllowFilter && View is TableView)
            {
                var tableview = View as TableView;
                if (!tableview.ShowAutoFilterRow) return;
                foreach (var col in this.Columns)
                {
                    //col.ColumnFilterMode = ColumnFilterMode.Value;
                    //col.ShowCriteriaInAutoFilterRow = true;
                    switch (col.FieldType.Name)
                    {
                        case "String":
                            col.AutoFilterCriteria = ClauseType.Contains;
                            break;
                        case "DateTime": //Kiểu DateTime Filter theo mặc định.
                            break;
                        default:
                            col.AutoFilterCriteria = ClauseType.Equals;
                            break;
                    }
                }
            }
        }

        public void CopyColumns(GridColumn ColCopy, Int32 RowCopy)
        {
            try
            {
                //If sValue = "" Or c1Grid.RowCount < 2 Then Exit Sub
                var tableView = View as TableView;
                if (this.VisibleRowCount < 2 || this.CurrentColumn.ReadOnly == true)
                    return;
                object sValue = this.GetFocusedValue();

                System.Windows.Forms.DialogResult Flag = default(System.Windows.Forms.DialogResult);
                Flag = System.Windows.Forms.MessageBox.Show(L3Resource.rL3("Copy_cot_du_lieu_cho") + Environment.NewLine + L3Resource.rL3("____-_Tat_ca_cac_cot_(nhan_Yes)") + Environment.NewLine + L3Resource.rL3("____-_Nhung_dong_con_trong_(nhan_No)"),
                    L3Resource.rL3("Thong_bao"), System.Windows.Forms.MessageBoxButtons.YesNoCancel, System.Windows.Forms.MessageBoxIcon.Information, System.Windows.Forms.MessageBoxDefaultButton.Button1);
                string valueCell = "";
                // Copy nhung dong con trong
                if (Flag == System.Windows.Forms.DialogResult.No)
                {
                    for (int i = RowCopy + 1; i < this.VisibleRowCount; i++)
                    {
                        valueCell = L3ConvertType.L3String(this.GetCellValue(i, ColCopy));
                        if (valueCell == "" || L3ConvertType.Number(valueCell) == 0 & ColCopy.HorizontalHeaderContentAlignment == System.Windows.HorizontalAlignment.Right)
                        {
                            this.SetCellValue(i, ColCopy, sValue);
                        }
                    }
                }
                else if (Flag == System.Windows.Forms.DialogResult.Yes)
                {
                    for (int i = RowCopy + 1; i < this.VisibleRowCount; i++)
                    {
                        this.SetCellValue(i, ColCopy, sValue);
                    }
                }
                else
                {
                    return;
                }

            }
            catch (Exception)
            {

            }

        }
        public void ExportToXLS(string fieldName)
        {
            ExportToXLS(fieldName, 1400);
        }

        public void ExportToXLS(string fieldName, int dblWidth)
        {
            ExportToXLS(fieldName, dblWidth, null);
        }
        public void ExportToXLS(string fieldName, DataTemplate header)
        {
            ExportToXLS(fieldName, 1400, header);
        }
        private void ExportXLS(string fieldName, int dblWidth, DataTemplate header)
        {
            try
            {
                using (PrintableControlLink link = new PrintableControlLink(View, "Grid Document"))
                {
                    XlsExportOptionsEx optionEx = new XlsExportOptionsEx();
                    optionEx.ExportType = DevExpress.Export.ExportType.DataAware;
                    optionEx.ShowColumnHeaders = DevExpress.Utils.DefaultBoolean.True;
                    optionEx.ShowGridLines = true;
                    optionEx.ShowTotalSummaries = DevExpress.Utils.DefaultBoolean.True;
                    if (header != null)
                    {
                        link.PageHeaderTemplate = header;
                        optionEx.AllowCellMerge = DevExpress.Utils.DefaultBoolean.True;
                    }
                    optionEx.TextExportMode = TextExportMode.Value;
                    optionEx.ShowGroupSummaries = DevExpress.Utils.DefaultBoolean.True;
                    optionEx.FitToPrintedPageWidth = false;
                    link.ExportToXls(fieldName, optionEx);
                }
                System.Diagnostics.Process.Start(fieldName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ExportToXLS(string fieldName, int dblWidth, DataTemplate header)
        {
            string[] sArr = fieldName.Split('.');
            if (sArr.Length > 0)
            {
                string sPathFile = "";
                for (int i = 0; i < sArr.Length - 1; i++)
                {
                    sPathFile += sArr[i];
                }
                sPathFile += ".xlsx";
                ExportToXlsx(sPathFile, 1400, header);
            }
            else
            {
                ExportXLS(fieldName, 1400, header);
            }
        }

        public void ExportToXlsx(string fieldName)
        {
            ExportToXlsx(fieldName, 1400);
        }

        public void ExportToXlsx(string fieldName, int dblWidth)
        {
            ExportToXlsx(fieldName, dblWidth, null);
        }
        public void ExportToXlsx(string fieldName, DataTemplate header)
        {
            ExportToXLS(fieldName, 1400, header);
        }

        public void ExportToXlsx(string fieldName, bool isShowHeaderColumn, bool isOpenFileExport)
        {
            ExportToXlsx(fieldName, 1400, null, isShowHeaderColumn, isOpenFileExport);
        }

        private void ExportToXlsx(string fieldName, int dblWidth, DataTemplate header, bool isShowHeaderColumn = true, bool isOpenFileExport = true)
        {
            try
            {
                bool bIsTableView = this.View is TableView;
                TableView tbv = null;
                TreeListView tlv = null;
                if (bIsTableView)
                {
                    tbv = (TableView)this.View;
                }
                else
                {
                    tlv = (TreeListView)this.View;
                }
                if (_IsUseOverlayHeaderByChildren)
                {
                    // Xuất excel cho trường hợp lưới vừa có sử dụng UseOverlayHeaderByChildren + ShowTotalSummary
                    bool bIsShowTotalSummary = this.View.ShowTotalSummary;
                    if (bIsShowTotalSummary)
                    {
                        // Xuất file chính có Header nhưng khong có dòng TotalSummary
                        this.View.PrintTotalSummary = false; // Nếu thỏa điều kiện thì luôn đặt là False (Khong hiển thị dòng TotalSummary)    
                        if (bIsTableView)
                        {
                            tbv.PrintColumnHeaders = true; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        else
                        {
                            tlv.PrintColumnHeaders = true; // Nếu thỏa điều kiện thì luôn đặt là True
                        }

                        if (bIsTableView)
                        {
                            tbv.PrintBandHeaders = true; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        else
                        {
                            tlv.PrintBandHeaders = true; // Nếu thỏa điều kiện thì luôn đặt là True
                        }

                    }
                    else // Như cũ
                    {
                        //(this.View as TableView).PrintColumnHeaders = isShowHeaderColumn; // Thiết lập export Header column
                        //(this.View as TableView).PrintBandHeaders = isShowHeaderColumn; // Thiết lập export Header column

                        if (bIsTableView)
                        {
                            tbv.PrintColumnHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        else
                        {
                            tlv.PrintColumnHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                        }

                        if (bIsTableView)
                        {
                            tbv.PrintBandHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        else
                        {
                            tlv.PrintBandHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                        }

                    }
                    using (PrintableControlLink link = new PrintableControlLink(View, "Grid Document"))
                    {
                        XlsxExportOptionsEx optionEx = new XlsxExportOptionsEx();
                        optionEx.ExportType = DevExpress.Export.ExportType.WYSIWYG;
                        optionEx.ShowColumnHeaders = DevExpress.Utils.DefaultBoolean.True;
                        optionEx.ShowGridLines = true;
                        optionEx.ShowTotalSummaries = DevExpress.Utils.DefaultBoolean.True;
                        if (header != null)
                        {
                            link.PageHeaderTemplate = header;
                            optionEx.AllowCellMerge = DevExpress.Utils.DefaultBoolean.True;
                        }
                        optionEx.TextExportMode = TextExportMode.Value;
                        optionEx.ShowGroupSummaries = DevExpress.Utils.DefaultBoolean.True;
                        optionEx.FitToPrintedPageWidth = false;
                        link.ExportToXlsx(fieldName, optionEx);
                    }
                    if (bIsShowTotalSummary)
                    {
                        // Xuất file phụ có dòng TotalSummary nhưng khong có Header
                        this.View.PrintTotalSummary = true; // Nếu thỏa điều kiện thì luôn đặt là True (Hiển thị dòng TotalSummary)    
                        //(this.View as TableView).PrintColumnHeaders = false; // Nếu thỏa điều kiện thì luôn đặt là False
                        //(this.View as TableView).PrintBandHeaders = false; // Nếu thỏa điều kiện thì luôn đặt là False

                        if (bIsTableView)
                        {
                            tbv.PrintColumnHeaders = false; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        else
                        {
                            tlv.PrintColumnHeaders = false; // Nếu thỏa điều kiện thì luôn đặt là True
                        }

                        if (bIsTableView)
                        {
                            tbv.PrintBandHeaders = false; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        else
                        {
                            tlv.PrintBandHeaders = false; // Nếu thỏa điều kiện thì luôn đặt là True
                        }
                        //PrintableControlLink link1 = new PrintableControlLink(this.View, "Grid Document"); // Bỏ dòng này, nếu có dòng này thì in ra dòng Total Summary khong format kiểu số được
                        //link1.ExportToXlsx(fieldName.Replace(".xlsx", "_Temp.xlsx"));
                        tbv.ExportToXlsx(fieldName.Replace(".xlsx", "_Temp.xlsx")); // In ra file excel CÓ dòng Total Summary CÓ format kiểu số (đây là file tạm chỉ phục vụ cho việc lấy dòng TotalSummary)

                        // Load file excel tạm
                        DevExpress.Spreadsheet.Workbook wbSource = new DevExpress.Spreadsheet.Workbook();
                        wbSource.LoadDocument(fieldName.Replace(".xlsx", "_Temp.xlsx"));
                        InsertString(ref wbSource, L3Resource.rL3("Tong_cong"), fieldName.Replace(".xlsx", "_Temp.xlsx"));

                        // Load file excel chính (file sẽ hiển thị lên màn hình)
                        DevExpress.Spreadsheet.Workbook wbDest = new DevExpress.Spreadsheet.Workbook();
                        wbDest.LoadDocument(fieldName);
                        DevExpress.Spreadsheet.Worksheet sheetDest = wbDest.Worksheets[0];

                        //int indexRowStart = sheetDest.Cells.CurrentRegion.RowCount; // Dùng cái này không lấy đúng số dòng trong trường hợp dòng có dữ liệu và dòng khong có dữ liệu xen kẽ nhau
                        //int indexColStart = sheetDest.Cells.CurrentRegion.ColumnCount;

                        int indexRowStart = sheetDest.GetUsedRange().RowCount;
                        int indexColStart = sheetDest.GetUsedRange().ColumnCount;

                        wbDest.BeginUpdate();
                        sheetDest.Rows.Insert(indexRowStart, 1); // Thêm dòng mới ở vị trí cuối trong file excel chính
                        DevExpress.Spreadsheet.RowCollection rows = wbSource.Worksheets[0].Rows; // Lấy các dòng đang có ở file tạm
                        sheetDest.Range.FromLTRB(0, indexRowStart, indexColStart, indexRowStart).CopyFrom(rows[rows.LastUsedIndex], DevExpress.Spreadsheet.PasteSpecial.All); // Copy dòng TotalSummary ở file tạm gắn vào vị trí dòng cuối ở file chính

                        RemoveFirstRowError(ref wbDest); // Xóa dòng lỗi đầu tiên trong file excel sau khi xuất ra (lưới có sử dụng IsUseOverlayHeaderByChildren thì khi xuất mới bị)
                        wbDest.EndUpdate();
                        // Lưu file
                        wbDest.SaveDocument(fieldName, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
                        System.IO.File.Delete(fieldName.Replace(".xlsx", "_Temp.xlsx")); // Xóa file tạm
                    }
                    else
                    {
                        // Load file excel chính (file sẽ hiển thị lên màn hình)
                        DevExpress.Spreadsheet.Workbook wbDest = new DevExpress.Spreadsheet.Workbook();
                        wbDest.LoadDocument(fieldName);
                        wbDest.BeginUpdate();
                        RemoveFirstRowError(ref wbDest); // Xóa dòng lỗi đầu tiên trong file excel sau khi xuất ra (lưới có sử dụng IsUseOverlayHeaderByChildren thì khi xuất mới bị)
                        wbDest.EndUpdate();
                        // Lưu file
                        wbDest.SaveDocument(fieldName, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
                    }
                }
                else
                {
                    //(this.View as TableView).PrintColumnHeaders = isShowHeaderColumn; // Thiết lập export Header column
                    //(this.View as TableView).PrintBandHeaders = isShowHeaderColumn; // Thiết lập export Header column

                    if (bIsTableView)
                    {
                        tbv.PrintColumnHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                    }
                    else
                    {
                        tlv.PrintColumnHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                    }

                    if (bIsTableView)
                    {
                        tbv.PrintBandHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                    }
                    else
                    {
                        tlv.PrintBandHeaders = isShowHeaderColumn; // Nếu thỏa điều kiện thì luôn đặt là True
                    }

                    using (PrintableControlLink link = new PrintableControlLink(View, "Grid Document"))
                    {
                        XlsxExportOptionsEx optionEx = new XlsxExportOptionsEx();

                        optionEx.ExportType = DevExpress.Export.ExportType.WYSIWYG;
                        optionEx.ShowColumnHeaders = DevExpress.Utils.DefaultBoolean.True;
                        optionEx.ShowGridLines = true;
                        optionEx.ShowTotalSummaries = DevExpress.Utils.DefaultBoolean.True;
                        if (header != null)
                        {
                            link.PageHeaderTemplate = header;
                            optionEx.AllowCellMerge = DevExpress.Utils.DefaultBoolean.True;
                        }
                        optionEx.TextExportMode = TextExportMode.Value;
                        optionEx.ShowGroupSummaries = DevExpress.Utils.DefaultBoolean.True;
                        optionEx.FitToPrintedPageWidth = false;
                        link.ExportToXlsx(fieldName, optionEx);
                    }
                }
                if (isOpenFileExport)
                    System.Diagnostics.Process.Start(fieldName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InsertString(ref DevExpress.Spreadsheet.Workbook wb, string stringInsert, string fieldName)
        {
            try
            {
                // Hàm này thao tác trong file excel tạm
                DevExpress.Spreadsheet.Worksheet ws = wb.Worksheets[0];
                DevExpress.Spreadsheet.RowCollection rs = ws.Rows;
                DevExpress.Spreadsheet.Range range = ws.GetUsedRange();
                bool bIsMerge = false;
                wb.BeginUpdate();
                if (L3ConvertType.L3String(rs[rs.LastUsedIndex][0].Value) == "") // Kiểm tra dòng Summary cột đầu tiên trong file tạm
                {
                    if (stringInsert == L3Resource.rL3("Tong_cong"))
                    {
                        range[rs.LastUsedIndex, 0].Value = stringInsert;
                        range[rs.LastUsedIndex, 0].Font.FontStyle = DevExpress.Spreadsheet.SpreadsheetFontStyle.Bold;
                        bIsMerge = true;
                    }
                }
                else // Nếu cột đầu tiên của dòng Summary có dữ liệu
                {
                    if (stringInsert == L3Resource.rL3("Tong_cong"))
                        range[rs.LastUsedIndex, 0].Value = stringInsert + ": " + range[rs.LastUsedIndex, 0].Value;
                }
                if (bIsMerge)
                {
                    for (int i = 1; i < range.ColumnCount; i++)
                    {
                        if (L3ConvertType.L3String(range[rs.LastUsedIndex, i].Value) != "")
                        {
                            DevExpress.Spreadsheet.Column ColFirst = ws.Columns[0];
                            DevExpress.Spreadsheet.Column ColEnd = ws.Columns[i - 1];
                            ws.MergeCells(ws.Range[ColFirst.Heading + (rs.LastUsedIndex + 1) + ":" + ColEnd.Heading + (rs.LastUsedIndex + 1)]);
                            break;
                        }
                    }
                }
                range.Borders.BottomBorder.Color = System.Drawing.Color.Black;
                range.Borders.BottomBorder.LineStyle = DevExpress.Spreadsheet.BorderLineStyle.Thin;
                wb.EndUpdate();
                wb.SaveDocument(fieldName, DevExpress.Spreadsheet.DocumentFormat.Xlsx);
            }
            catch (Exception ex)
            {
            }
        }

        private void RemoveFirstRowError(ref DevExpress.Spreadsheet.Workbook wbDest)
        {
            bool bAllowRemove = false;
            try
            {
                DevExpress.Spreadsheet.Worksheet sheetDest = wbDest.Worksheets[0];
                if (sheetDest.Rows[0].Height > 15) return;
                DevExpress.Spreadsheet.Range range = sheetDest.GetUsedRange();
                for (int j = 0; j < range.ColumnCount; j++)
                {
                    if (!range[0, j].IsMerged && !bAllowRemove)
                    {
                        bAllowRemove = true;
                        j = 0;
                    }
                    if (range[0, j].IsMerged && bAllowRemove)
                        range[1, j].Value = range[0, j].Value;
                }
                if (bAllowRemove)
                {
                    sheetDest.Rows.Remove(0); // Xóa dòng thứ 0 bị lỗi trong file excel.(ID:250864)
                    range.Borders.TopBorder.Color = System.Drawing.Color.Black;
                    range.Borders.TopBorder.LineStyle = DevExpress.Spreadsheet.BorderLineStyle.Thin;
                    bAllowRemove = false;
                }
            }
            catch (Exception ex)
            {
                bAllowRemove = false;
                MessageBox.Show(ex.Message);
            }
        }




        public void ExportToXlsxNew(string fieldName,
            string sModuleID, string sFormID, string sExportTypeID)
        {
            try
            {
                ExportExcelNew een = new ExportExcelNew();
                een.FilePathExcelData = fieldName.Replace(".xlsx", "_Temp.xlsx");
                een.ModuleID = sModuleID;
                een.FormID = sFormID;
                een.ExportTypeID = sExportTypeID;
                een.Tdbg = this;
                een.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                een.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void FocusRowHandle(int indexRowFocus)
        {
            if (this.View is TableView)
            {
                TableView tbl = (TableView)this.View;
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    tbl.MoveFocusedRow(indexRowFocus);
                    tbl.SelectRow(indexRowFocus);
                }), DispatcherPriority.Render);

                this.SelectedItem = indexRowFocus;
                tbl.FocusedRowHandle = indexRowFocus;
            }

        }
        public bool DeleteRowFocusEvent()
        {
            try
            {
                //---------------------------------------------------------------------------
                //Xử lý refreah lưới
                for (int i = 0; i < this.VisibleRowCount; i++)
                {
                    DataRow drLoop = (this.GetRow(this.GetRowHandleByVisibleIndex(i)) as DataRowView).Row;
                    DataRow drCurrent = (this.CurrentItem as DataRowView).Row;

                    if (drLoop == drCurrent)
                    {
                        // Nếu bên dưới có dòng thì chuyển xuống dòng dưới
                        if (i < (this.VisibleRowCount - 1))
                        {
                            int indexRowFocus = this.GetRowHandleByVisibleIndex(i);
                            FocusRowHandle(indexRowFocus);
                        }
                        else
                        {
                            int indexRowFocus = this.GetRowHandleByVisibleIndex(0);
                            FocusRowHandle(indexRowFocus);
                        }
                        (this.ItemsSource as DataTable).Rows.Remove(drCurrent);
                        break;
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}