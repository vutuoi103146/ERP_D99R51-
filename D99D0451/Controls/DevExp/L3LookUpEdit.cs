using DevExpress.Xpf.Grid.LookUp;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Input;
using DevExpress.Xpf.Grid;
using System.ComponentModel;
using DevExpress.Data.Filtering;
namespace Lemon3.Controls.DevExp
{
    public class L3LookUpEdit : LookUpEdit
    {
        private bool _isInputNotList = false;
        public bool IsInputNotList
        {
            set
            {
                _isInputNotList = value;
                obj.IsInputNotList = value;
            }
            get
            {
                return _isInputNotList;
            }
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

        GridControl devGrid = null;
        public void SetColumnDependency(GridControl devGrid, GridColumn COL)
        {
            SetColumnDependency(devGrid, COL, COL.FieldName);
            
        }

        public void SetColumnDependency(GridControl devGrid, GridColumn COL, String sFieldName)
        {
            if (dicColDependency == null) dicColDependency = new Dictionary<string, GridColumn>();
            if (!dicColDependency.ContainsKey(sFieldName))
            {
                dicColDependency.Add(sFieldName, COL);
            }
            this.devGrid = devGrid;
        }
        private Dictionary<string, GridColumn> dicColDependency = null;
        private L3LookUpEditProcessNewValue obj = null;
        public L3LookUpEdit(): base()
        {
            this.AssignNullValueOnClearingEditText = true;
            this.NullValueButtonPlacement = null;
            this.ShowNullTextForEmptyValue = true;
            this.ImmediatePopup = true;
            obj = new L3LookUpEditProcessNewValue(_isInputNotList, devGrid, dicColDependency);
            this.ProcessNewValue += obj.ProcessNewValue;
            this.PopupOpening += L3LookUpEdit_PopupOpening;
            this.EditorActivated += L3LookUpEditCustom_EditorActivated;
            this.PopupClosing+=L3LookUpEdit_PopupClosing;
        }

        #region "Hàm xử lý Cusom Filter"
        private void L3LookUpEditCustom_EditorActivated(object sender, System.Windows.RoutedEventArgs e)
        {
            LookUpEdit tdbc = (LookUpEdit)sender;
            if (!_IsFilterAllColumns)
            {
                if (tdbc == null) return;
                tdbc.AutoComplete = false;
                return;
            }
            // Khi màn hình vừa mở lên sẽ chạy vào sự kiện này để cài đặt cho các combo có sử dụng thuộc tính IsFilterAllColumns = True
            if (tdbc == null) return;
            tdbc.AutoComplete = false;
            tdbc.IncrementalFiltering = false;
            tdbc.ImmediatePopup = true;
        }

        private CriteriaOperator initial = null;
        private bool isGetInitial = false;
        protected override void OnKeyUp(System.Windows.Input.KeyEventArgs e)
        {
            string displayText = this.DisplayText;
            GridControl gridDropdown = this.GetGridControl();
            if (this.IsPopupOpen)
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
            if (!String.IsNullOrEmpty(displayText) && displayText.Length > 0 && this.Text != displayText)
            {
                // Nếu text có thay đổi (displayText) so với dữ liệu đang được chọn (this.Text)
                if (!_IsFilterAllColumns) return;
                if (!this.IsPopupOpen) return;
                if ((this.StyleSettings == null || this.StyleSettings is LookUpEditStyleSettings) && !(this.StyleSettings is MultiSelectLookUpEditStyleSettings) && !(this.StyleSettings is TokenLookUpEditStyleSettings) && !(this.StyleSettings is ExcelColumnFilterPopupBaseEditStyleSettings) && !(this.StyleSettings is SearchLookUpEditStyleSettings) && !(this.StyleSettings is SearchTokenLookUpEditStyleSettings))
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
                            if (this.AutoComplete)
                                list.Add(new OperandValue() { Value = this.AutoSearchText });
                            else
                                list.Add(new OperandValue() { Value = this.DisplayText });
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
                    if (this.IsPopupOpen)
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

        protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
        }

        #endregion
        
        void L3LookUpEdit_GotFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            this.SelectAll();
        }

        protected override void OnPopupClosed()
        {
            base.OnPopupClosed();
            GridControl grid = GetGridControl();
            if (grid != null)
            {
                grid.FilterString = "";
            }
        }
        protected override void OnPopupOpened()
        {
            base.OnPopupOpened();
            if (grid == null)
            {
                grid = GetGridControl();
                if (grid != null)
                {
                    if (grid.SelectionMode == MultiSelectMode.MultipleRow)
                    {
                        grid.SubstituteFilter += grid_SubstituteFilter;
                        this.PopupContentSelectionChanged += L3LookUpEdit_PopupContentSelectionChanged;
                    }
                }
            }
        }

        void L3LookUpEdit_PopupContentSelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            try
            {
                GridControl grid = this.GetGridControl() as GridControl;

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
            catch(Exception ex)
            {

            }
           
        }
        private GridControl grid = null;
        void L3LookUpEdit_PopupClosing(object sender, DevExpress.Xpf.Editors.ClosePopupEventArgs e)
        {
            isGetInitial = false;
            initial = null;
            GridControl grid = GetGridControl();
            if (grid != null)
            {
                grid.FilterString = "";
            }
        }

        void L3LookUpEdit_PopupOpening(object sender, DevExpress.Xpf.Editors.OpenPopupEventArgs e)
        {
            if (grid == null)
            {
                grid = GetGridControl();
                if (grid !=null)
                {
                    if ( grid.SelectionMode == MultiSelectMode.MultipleRow)
                    {
                        grid.SubstituteFilter += grid_SubstituteFilter;
                    }
                }
            }
            if (this.IsReadOnly) e.Cancel = true;
        }

        void grid_SubstituteFilter(object sender, DevExpress.Data.SubstituteFilterEventArgs e)
        {
            GridControl grid = sender as GridControl;
            int iSelectItems = grid.SelectedItems.Count;
            if (iSelectItems == 0) return;

            List<string> lsSelected = new List<string>();
            for (int i = 0; i < iSelectItems; i++)
            {
                DataRowView drv = grid.SelectedItems[i] as DataRowView;
                lsSelected.Add(drv.Row[this.ValueMember].ToString());
            }

            e.Filter = GroupOperator.Or(e.Filter, new InOperator(this.ValueMember, lsSelected));
        }
        public String ReturnValue()
        {
            return ReturnValue(this.ValueMember);
        }
        public static string ReturnValue(L3LookUpEdit combo) 
        {
            if (combo == null) return "";
            return combo.ReturnValue();

        }
        /// <summary>
        /// Hàm lấy giá trị truyền xuống Store dạng ('A'; "B'; 'C')
        /// </summary>
        /// <returns></returns>
        public String ReturnValueForStore()
        {
           return ReturnValue(this.ValueMember, true);
        }
        public String ReturnValue(String sFieldName, bool bStore)
        {
             String strResult = null;
            try
            {
                if (this.ItemsSource == null) return "";
                if (this.Text == "") return "";

                if (this.StyleSettings is MultiSelectLookUpEditStyleSettings)
                {
                    strResult = "";
                    try
                    {
                        IEnumerable<object> selectItems = this.SelectedItems;
                        bool First = true;
                        foreach (object obj in selectItems)
                        {
                            if (obj is DataRowView)
                            {
                                if (!First) strResult += ";";
                                if (bStore)
                                {
                                    strResult += String.Format("'{0}'", (((DataRowView)obj)[sFieldName]));
                                }
                                else
                                {
                                    strResult += String.Format("{0}", (((DataRowView)obj)[sFieldName]));
                                }
                                First = false;
                            }
                        }
                    }
                    catch
                    {
                        strResult = "";
                        //if (bStore) strResult = String.Format("'{0}'", strResult);
                    }
                    if (bStore) strResult = "(" + strResult + ")";
                }
                else
                {
                    Object oItem = this.SelectedItem;
                    if (oItem == null) return "";
                    if (oItem is DataRowView)
                    {
                        DataRowView drowView = (DataRowView)oItem;
                        strResult = L3ConvertType.L3String(drowView[sFieldName]);
                    }
                }
                return strResult;

            }
            catch (Exception ex)
            {
               // D99D0041.D99C0008.MsgL3(ex.Message);
                return "";
            }
        }
        public String ReturnValue(String sFieldName)
        {
           return ReturnValue(sFieldName, false);
        }
       
      
        private Dictionary<string, string> dicCaptionColumn;
        private L3SetCaptionColumn set = null;
        public  void SetCaptionColumn(string sFieldName, string sCaption)
        {
            if (dicCaptionColumn == null) dicCaptionColumn = new Dictionary<string, string>();
            if (!dicCaptionColumn.ContainsKey(sFieldName))
            {
                dicCaptionColumn.Add(sFieldName, sCaption);
            }
            if (set == null)
            {
                set = new L3SetCaptionColumn(this as LookUpEdit, dicCaptionColumn);
            }
        }
        
    }
}
