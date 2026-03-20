using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid.LookUp;
using DevExpress.Xpf.Editors.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using DevExpress.Xpf.Grid;
using System.Windows.Input;
using DevExpress.Data.Filtering;
using System.Windows;


namespace Lemon3.Controls.DevExp
{
    public class L3LookUpEditSettings: LookUpEditSettings
    {
        public bool IsInputNotList = false;
        GridControl devGrid = null;
        public void SetColumnDependency(GridControl devGrid, GridColumn COL)
        {
            SetColumnDependency(devGrid, COL, COL.FieldName);
        }
        private bool _IsFilterAllColumns = false;

        public bool IsFilterAllColumns
        {
            set
            {
                _IsFilterAllColumns = value;
            }
            get
            {
                return _IsFilterAllColumns;
            }
        }

        #region "Hàm xử lý Cusom Filter"
        private GridControl gridDropdown = null;

        void L3LookUpEditSettingsCustom_EditorActivated(object sender, RoutedEventArgs e)
        {
            LookUpEdit tdbc = (LookUpEdit)sender;
            if (!_IsFilterAllColumns)
            {
                if (tdbc == null) return;
                tdbc.AutoComplete = false;
                return;
            }
            // Khi màn hình vừa mở lên sẽ chạy vào sự kiện này để cài đặt cho các dropdown có sử dụng thuộc tính IsFilterAllColumns = True
            if (tdbc == null) return;
            tdbc.AutoComplete = false;
            tdbc.IncrementalFiltering = false;
            tdbc.ImmediatePopup = true;
        }

        void L3LookUpEditSettingsCustom_PopupClosing(object sender, DevExpress.Xpf.Editors.ClosePopupEventArgs e)
        {
            var look = sender as LookUpEdit;
            isGetInitial = false;
            initial = null;
            GridControl grid = look.GetGridControl();
            if (grid != null)
                grid.FilterString = "";
        }

        private CriteriaOperator initial = null;
        private bool isGetInitial = false;
        void L3LookUpEditSettings_KeyUp(object sender, KeyEventArgs e)
        {
            var lookup = sender as LookUpEdit;
            string displayText = lookup.DisplayText;
            gridDropdown = lookup.GetGridControl();
            if (lookup.IsPopupOpen)
            {
                if (!isGetInitial)
                {
                    isGetInitial = true;
                    if (gridDropdown != null)
                        initial = gridDropdown.FilterCriteria; // Lấy điều kiện lọc đang có tại màn hình dùng sự kiện _PopupOpend() để filter
                }
            }
            else
            {

            }
            if (!String.IsNullOrEmpty(displayText) && displayText.Length > 0 && lookup.Text != displayText)
            {
                // Nếu text có thay đổi (displayText) so với dữ liệu đang được chọn (this.Text)
                if (!_IsFilterAllColumns) return;
                if (!lookup.IsPopupOpen) return;
                if ((lookup.StyleSettings == null || lookup.StyleSettings is LookUpEditStyleSettings) && !(lookup.StyleSettings is MultiSelectLookUpEditStyleSettings) && !(lookup.StyleSettings is TokenLookUpEditStyleSettings) && !(lookup.StyleSettings is ExcelColumnFilterPopupBaseEditStyleSettings) && !(lookup.StyleSettings is SearchLookUpEditStyleSettings) && !(lookup.StyleSettings is SearchTokenLookUpEditStyleSettings))
                {
                    if (gridDropdown != null)
                    {
                        GroupOperator g_Default = new GroupOperator() { OperatorType = GroupOperatorType.Or };
                        // Lấy fieldname từng cột để thêm vào điều kiện Lọc
                        foreach (GridColumn cols in gridDropdown.Columns)
                        {
                            if (cols.Visible == false) continue; // Khong lọc cột ẩn
                            List<CriteriaOperator> list = new List<CriteriaOperator>();
                            list.Add(new OperandProperty() { PropertyName = cols.FieldName });
                            // Nếu text gợi ý hiển thị phía sau ký tự nhập, thì chỉ lấy ký tự nhập (ngược lại thì sẽ lấy text gợi ý)
                            if (lookup.AutoComplete)
                                list.Add(new OperandValue() { Value = lookup.AutoSearchText });
                            else
                                list.Add(new OperandValue() { Value = lookup.DisplayText });
                            g_Default.Operands.Add(new FunctionOperator(FunctionOperatorType.Contains, list));
                        }
                        GroupOperator g_Initial = new GroupOperator() { OperatorType = GroupOperatorType.And };
                        if (initial != null) // Màn hình có dùng sự kiện _PopupOpend() để filter
                        {
                            g_Initial.Operands.Add(initial);
                            g_Initial.Operands.Add(g_Default);
                            gridDropdown.FilterCriteria = g_Initial;
                        }
                        else
                            gridDropdown.FilterCriteria = g_Default;
                        gridDropdown.View.ShowFilterPanelMode = ShowFilterPanelMode.Never;
                    }
                }
            }
            else
            {
                // TH1: Popup đang đóng => xoá trống
                // TH2: Popup đang mở => xoá trống
                // TH3: Có nhấn phím nhưng không làm thay đổi text (VD: Down, Up, Left, Right) khi popup đang đóng hoặc đang mở
                // => Cả 3 TH nếu popup đang mở thì sẽ filter lại bằng điều kiện khi dùng sự kiện _PopupOpened() ở tại form đó
                if (gridDropdown != null)
                {
                    if (lookup.IsPopupOpen)
                        gridDropdown.FilterCriteria = initial;
                    else
                        gridDropdown.FilterCriteria = null;
                }
                if (e.Key == Key.Back)
                {
                    if (gridDropdown != null)
                        gridDropdown.SelectedItem = null;
                };
            }
            base.OnKeyUp(e);
        }

        void L3LookUpEditSettings_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var lookup = sender as LookUpEdit;
            base.OnPreviewKeyDown(e);
        }
        #endregion

        public void SetColumnDependency(GridControl devGrid,  GridColumn COL, String sFieldName)
        {
            if (dicColDependency == null) dicColDependency= new Dictionary<string,GridColumn>();
            if (! dicColDependency.ContainsKey(sFieldName) )
            {
                dicColDependency.Add(sFieldName, COL); 
            }
            this.devGrid = devGrid;
        }
        private Dictionary<string, GridColumn> dicColDependency = null;
       
        public override DevExpress.Xpf.Editors.IBaseEdit CreateEditor(bool assignEditorSettings, IDefaultEditorViewInfo defaultViewInfo, EditorOptimizationMode optimizationMode)
        {
            var editor = base.CreateEditor(assignEditorSettings,  defaultViewInfo, optimizationMode);
            if (editor is LookUpEdit)
            {
                ((LookUpEdit)editor).ProcessNewValue += new L3LookUpEditProcessNewValue(IsInputNotList,devGrid,dicColDependency).ProcessNewValue;
                ((LookUpEdit)editor).NullValueButtonPlacement = null;
                ((LookUpEdit)editor).ShowNullTextForEmptyValue = true;
                ((LookUpEdit)editor).AssignNullValueOnClearingEditText = true;
                ((LookUpEdit)editor).IsPopupOpen = false;
                ((LookUpEdit)editor).ImmediatePopup = true;
                ((LookUpEdit)editor).AutoComplete = false;
                ((LookUpEdit)editor).PreviewKeyDown += L3LookUpEditSettings_PreviewKeyDown;
                ((LookUpEdit)editor).KeyUp += L3LookUpEditSettings_KeyUp;
                ((LookUpEdit)editor).PopupClosing += L3LookUpEditSettingsCustom_PopupClosing;
                ((LookUpEdit)editor).EditorActivated += L3LookUpEditSettingsCustom_EditorActivated;
                ((LookUpEdit)editor).PopupContentSelectionChanged += L3LookUpEditSettings_PopupContentSelectionChanged;
                ((LookUpEdit)editor).Focus();
                lok = ((LookUpEdit)editor);
                if (dicCaptionColumn != null) { L3SetCaptionColumn set = new L3SetCaptionColumn(((LookUpEdit)editor), dicCaptionColumn); }
            } 
            return editor;
        }

        void L3LookUpEditSettings_PopupContentSelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            try
            {
                LookUpEdit look = (LookUpEdit)sender;
                GridControl grid = look.GetGridControl();
                if (grid.SelectionMode != MultiSelectMode.MultipleRow) return;
                int iSelectItems = grid.SelectedItems.Count;

                if (iSelectItems <= 1) return;
                DataRowView drvPercent = null;
                for (int i = 0; i < iSelectItems; i++)
                {
                    DataRowView drv = grid.SelectedItems[i] as DataRowView;
                    if (drv.Row[this.ValueMember].ToString() == "%")
                    {
                        drvPercent = drv;
                        break;
                    }
                }

                if (drvPercent != null)
                {
                    int iFindRow = grid.DataController.FindRowByRowValue(drvPercent);
                    int iIndexItem = grid.GetRowVisibleIndexByHandle(iFindRow);

                    Action action = () =>
                    {
                        grid.UnselectAll();
                        grid.SelectItem(iIndexItem);
                    };
                    Dispatcher.BeginInvoke(action);
                }
            }
            catch (Exception ex)
            {

            }
        }

      
       

        public void SetCaptionColumn(string sFieldName, string sCaption)
        {
            if (dicCaptionColumn == null) dicCaptionColumn = new Dictionary<string, string>();
            if (!dicCaptionColumn.ContainsKey(sFieldName))
            {
                dicCaptionColumn.Add(sFieldName, sCaption);
            }
        }

        private Dictionary<string, string> dicCaptionColumn;
        private static LookUpEdit lok;
        public String ReturnValue()
        {
            return ReturnValue(this.ValueMember);
        }
        public String ReturnValue(String sFieldName)
        {
            String strResult = null;
            try
            {
                if (lok == null || lok.ItemsSource == null) return "";
                if (lok.Text == "") return "";
                Object oItem = lok.SelectedItem;
                if (oItem == null) return "";
                if (oItem is DataRowView)
                {
                    DataRowView drowView = (DataRowView)oItem;
                    strResult = Lemon3.Functions.L3ConvertType.L3String(drowView[sFieldName]);
                }
            }
            catch (Exception ex)
            {
                D99D0041.D99C0008.MsgL3(ex.Message);
                return "";
            }

            return strResult.Trim();
        }

      
    }
}
        