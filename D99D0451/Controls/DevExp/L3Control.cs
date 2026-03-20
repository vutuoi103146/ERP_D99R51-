using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using Lemon3.Functions;
using Lemon3.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Lemon3.Controls.DevExp
{
    /// <summary>
    /// Lớp xây dựng những hàm chung cho các control sử dụng WPF
    /// </summary>
    public class L3Control : Lemon3.Controls.L3ControlBase
    {
        public static void SetBackColorObligatory(params Control[] columns)
        {
            if (columns == null) return;
            foreach (Control clm in columns)
            {
               if (clm != null) clm.Background = Lemon3.Styles.L3Styles.ConvertColorToSolidColorBrush(L3.Color_BackColorObliratory);
            }
        }
        public static void ReadOnlyControl(bool? bReadOnly, params DependencyObject[] ctrl)
        {
            if (ctrl == null) return;
            foreach (DependencyObject e in ctrl)
            {
                if (e is BaseEdit) //TextEdit, TextBox, Date, Combo,....
                {
                    ((BaseEdit)e).IsReadOnly = L3ConvertType.L3Bool(bReadOnly);
                }
                else if (e is ToggleButton) //CheckBox, RadioButton,....
                {
                    ((ToggleButton)e).IsEnabled = !L3ConvertType.L3Bool(bReadOnly);
                }
            }
        }

        public static bool CheckValidDateFromTo(L3DateEdit devdateFrom, L3DateEdit devdateTo, bool bObligatory)
        {
            if (bObligatory && devdateFrom.Text == "" & devdateTo.Text == "")
            {
                D99D0041.D99C0008.MsgNotYetChoose(L3Resource.rL3("Ngay"));
                devdateFrom.Focus();
                return false;
            }
            else if (devdateTo.Text == "")
                devdateTo.EditValue = devdateFrom.EditValue;
            else if (devdateFrom.Text == "")
                devdateFrom.EditValue = devdateTo.EditValue;
            else
            {
                DateTime dt1, dt2 ;
                DateTime.TryParse(devdateFrom.EditValue.ToString(),out dt1);
                       DateTime.TryParse(devdateTo.EditValue.ToString(), out dt2);
                if (dt1.Date > dt2.Date )
                {
                    D99D0041.D99C0008.MsgL3(L3Resource.rL3("MSG000013"));
                    devdateTo.Focus();
                    return false;
                }
                
            }
            return true;
        }


        /// <summary>
        /// ReadOnly sử dụng cho GroupBox, Grid, StackPanel, WrapPanel, DockPanel, Canvas
        /// </summary>
        /// <param name="bReadOnly"></param>
        /// <param name="ctrlParent"></param>
        public static void ReadOnlyControlALL(bool? bReadOnly, DependencyObject ctrlParent, params DependencyObject[] ctrExclude)
        {
            if (ctrlParent == null) return;
            if (ctrlParent is Grid)
            {
                int count = VisualTreeHelper.GetChildrenCount(ctrlParent);
                for (int i = 0; i < count; i++)
                {
                    DependencyObject ctrlChird = VisualTreeHelper.GetChild(ctrlParent, i);
                    if (ctrlChird is Grid || ctrlChird is GroupBox || ctrlChird is StackPanel || ctrlChird is WrapPanel || ctrlChird is DockPanel || ctrlChird is Canvas)
                    {
                        ReadOnlyControlALL(bReadOnly, ctrlChird, ctrExclude);
                    }
                    else
                    {
                        if (ctrExclude != null && ctrExclude.Contains(ctrlChird)) continue;
                        ReadOnlyControl(bReadOnly, ctrlChird);
                    }
                }
            }
        }
        public static bool HaveChildrenControl(DependencyObject ctrl)
        {
            if (ctrl == null) return false;
            return VisualTreeHelper.GetChildrenCount(ctrl) > 0;
        }
        public static void ClearTextALL(DependencyObject ctrlParent)
        {
            if (ctrlParent == null) return;
            var ctrls_BaseEdit = FindVisualChildren<BaseEdit>(ctrlParent);
            foreach (BaseEdit ctrl in ctrls_BaseEdit)
            {
                ctrl.EditValue = "";
            }
            var ctrls_ToggleButton = FindVisualChildren<ToggleButton>(ctrlParent);
            foreach (ToggleButton ctrl in ctrls_ToggleButton)
            {
                if (ctrl.Name.StartsWith("PART_")) continue;
                ctrl.IsChecked = false;
            }
        }

        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
        public static void ClearText(params DependencyObject[] ctrl)
        {
            if (ctrl == null) return;
            foreach (DependencyObject e in ctrl)
            {
                if (e is BaseEdit) //TextEdit, TextBox, Date, Combo,....
                {
                    ((BaseEdit)e).EditValue = "";
                }
                else if (e is ToggleButton) //CheckBox, Radio Button,....
                {
                    ((ToggleButton)e).IsChecked = false;
                }
            }
        }
        public enum TypeMenu
        {
            Add = 0,
            Edit = 1,
            View = 2,
            Delete = 3,
            ListALL = 4,
            SysInfo = 5,
            ExportToExcel = 6,
            Approve = 7,
            Print = 8,
            PivotGrid =9,
            Copy =10,
            ImportData =11,
            ExportExcelDirect = 12,
            ShowDetail = 13,
            CancelApprove = 14,
            Expand =15,
            Collapse 
        }
        public static string GetURIMenu(TypeMenu typeMenu)
        {
            switch (typeMenu)
            {
                case TypeMenu.Add:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/add.ico";
                case TypeMenu.Edit:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Edit.png";
                case TypeMenu.View:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/view.ico";
                case TypeMenu.Delete:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/delete.ico";
                case TypeMenu.ListALL:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/ListAll.ico";
                case TypeMenu.SysInfo:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Info.png";
                case TypeMenu.ExportToExcel:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/ExportToExcel.png";
                case TypeMenu.Approve:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Approve.ico";
                case TypeMenu.CancelApprove:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/CancelApprove.png";
                case TypeMenu.Print:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Print16x16.png";
                case TypeMenu.ShowDetail:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/ViewDetail.png";
                case TypeMenu.PivotGrid:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/PivotGrid.png";
                case TypeMenu.Copy:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/copy.ico";
                case TypeMenu.ImportData:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/ImportData.gif";
                case TypeMenu.ExportExcelDirect:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/ExportExcelDirect.gif";
                case TypeMenu.Expand:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Expand.png";
                case TypeMenu.Collapse:
                    return "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Collapse.png";

                default:
                    return "";
            };
        }
        public static void CheckMenu(string formName, MainMenuControl menu, ContextMenu popupMenu, int gridRowCount, bool useFind, bool checkCloseBook)
        {
            CheckMenu(formName, menu, popupMenu, gridRowCount, useFind, checkCloseBook, true);
        }
        public static void CheckMenu(string formName, MainMenuControl menu, ContextMenu popupMenu, int gridRowCount, bool useFind, bool checkCloseBook, bool checkPeriod13)
        {
            CheckMenu(formName, menu, popupMenu, gridRowCount, useFind, checkCloseBook, checkPeriod13, "");
        }
        public static void CheckMenu(string formName, MainMenuControl menu, ContextMenu popupMenu, int gridRowCount, bool useFind, bool checkCloseBook, bool checkPeriod13, string formPermissionImport)
        {
            CheckMenuPrivate(formName, menu, null, popupMenu, gridRowCount, useFind, checkCloseBook, checkPeriod13, formPermissionImport);
        }

        public static void CheckMenu(string formName, MainMenuControl menu, PopupMenu popupMenu, int gridRowCount, bool useFind, bool checkCloseBook)
        {
            CheckMenu(formName, menu, popupMenu, gridRowCount,useFind , checkCloseBook, true);
        }
        public static void CheckMenu(string formName, MainMenuControl menu, PopupMenu popupMenu, int gridRowCount, bool useFind, bool checkCloseBook, bool checkPeriod13)
        {
            CheckMenu(formName, menu, popupMenu, gridRowCount, useFind, checkCloseBook, checkPeriod13, "");
        }
        public static void CheckMenu(string formName, MainMenuControl menu, PopupMenu popupMenu, int gridRowCount, bool useFind, bool checkCloseBook, bool checkPeriod13, string formPermissionImport)
        {
            CheckMenuPrivate(formName, menu, popupMenu, null, gridRowCount, useFind, checkCloseBook, checkPeriod13, formPermissionImport);
        }


        private static void CheckMenuPrivate(string formName, MainMenuControl menu, PopupMenu popupDEMenu, ContextMenu popupContextMenu, int gridRowCount, bool useFind, bool checkCloseBook, bool checkPeriod13, string formPermissionImport)
        {
            //Update 14/01/2011: kiểm tra kỳ 13, form nào kiểm tra Khóa sổ thì kiểm tra kỳ 13
            //Trừ trường hợp Khóa phiếu không kiểm tra kỳ 13 
            bool bPeriod13 = true;
            if (checkPeriod13 & L3.TranMonth == 13)
                bPeriod13 = false;
            int per = L3Permissions.ReturnPermission(formName);
            int perImport = L3Permissions.ReturnPermission(formPermissionImport);
            //Manin Menu
            if (menu != null)
            {
                foreach (FrameworkContentElement c in menu.Items)
                {
                    bool bExiststandard = true;
                    bool bEnabled = PermissionMenu(c.Name, gridRowCount, useFind, checkCloseBook, bPeriod13, per, ref bExiststandard, perImport);
                    if (bExiststandard)
                        c.IsEnabled = bEnabled;
                }
            }
            //PopUp Menu Dev Express
            if (popupDEMenu != null)
            {
                foreach (FrameworkContentElement c in popupDEMenu.Items)
                {
                    bool bExiststandard = true;
                    bool bEnabled = PermissionMenu(c.Name, gridRowCount, useFind, checkCloseBook, bPeriod13, per, ref bExiststandard, perImport);
                    if (bExiststandard)
                        c.IsEnabled = bEnabled;
                }
            }
            //PopUp menu Windows
            if (popupContextMenu != null)
            {
                for (int i = 0; i <= popupContextMenu.Items.Count - 1; i++)
                {
                    if ((popupContextMenu.Items[i]) is Separator)
                        continue;
                    MenuItem _with2 = (MenuItem)popupContextMenu.Items[i];
                    bool bExiststandard = true;
                    bool bEnabled = PermissionMenu(_with2.Name, gridRowCount, useFind, checkCloseBook, bPeriod13, per, ref bExiststandard, perImport);
                    if (bExiststandard)
                        _with2.IsEnabled = bEnabled;
                }
            }


        }
        public static L3Window GetL3Window(DependencyObject ctrl)
        {
            if (ctrl == null) return null;
            if (ctrl is L3Window)
            {
                return (L3Window)ctrl;
            }
            return GetL3Window(VisualTreeHelper.GetParent(ctrl));
        }
        private static string ReplaceAndToEntry(Object sText)
        {
            return L3ConvertType.L3String(sText).Replace("_", "");
        }

        private static void SetShortcutItem(BarButtonItem item)
        {
            string sURI = "";
            item.BarItemDisplayMode = BarItemDisplayMode.ContentAndGlyph;
            switch (item.Name)
            {
                case "mnsAdd":
                case "tsbAdd":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Them"));
                    sURI = GetURIMenu(TypeMenu.Add);
                    item.KeyGesture = new KeyGesture(Key.N, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+N)";
                    break;
                case "mnsView":
                case "tsbView":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Xem"));
                    sURI = GetURIMenu(TypeMenu.View);
                    item.KeyGesture = new KeyGesture(Key.W, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+W)";
                    break;
                case "mnsInherit":
                case "tsbInherit":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Ke_thu_a"));
                    sURI = GetURIMenu(TypeMenu.Copy);
                    item.KeyGesture = new KeyGesture(Key.Y, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+Y)";
                    break;
            
                case "mnsEdit":
                case "tsbEdit":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Sua"));
                    sURI = GetURIMenu(TypeMenu.Edit);
                    item.KeyGesture = new KeyGesture(Key.E, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+E)";
                    break;
                case "mnsDelete":
                case "tsbDelete":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Xoa"));
                    sURI = GetURIMenu(TypeMenu.Delete);
                    item.KeyGesture = new KeyGesture(Key.D, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+D)";
                    break;
                case "mnsListAll":
                case "tsbListAll":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Liet_ke_tat_ca"));
                    sURI = GetURIMenu(TypeMenu.ListALL);
                    item.KeyGesture = new KeyGesture(Key.T, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+T)";
                    break;
                case "mnsSysInfo":
                case "tsbSysInfo":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Thong_tin__he_thong"));
                    sURI = GetURIMenu(TypeMenu.SysInfo);
                    item.KeyGesture = new KeyGesture(Key.I, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+I)";
                    break;
                case "mnsExportToExcel":
                case "tsbExportToExcel":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Xuat__Excel"));
                    sURI = GetURIMenu(TypeMenu.ExportToExcel);
                    item.KeyGesture = new KeyGesture(Key.X, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+X)";
                    break;

                case "mnsExportExcelDirect":
                case "tsbExportExcelDirect":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("MSG000052"));
                    sURI = GetURIMenu(TypeMenu.ExportExcelDirect);
                    item.KeyGesture = new KeyGesture(Key.Z, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+Z)";
                    break;

                case "mnsApprove":
                case "tsbApprove":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Duyet"));
                    sURI = GetURIMenu(TypeMenu.Approve);
                    item.KeyGesture = new KeyGesture(Key.R, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+R)";
                    break;

                case "mnsCancelApprove":
                case "tsbCancelApprove":
                    item.Content = L3Resource.rL3("Do_duyet");
                    sURI = GetURIMenu(TypeMenu.CancelApprove);
                    item.KeyGesture = new KeyGesture(Key.R, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+Q)";
                    break;

                case "mnsPrint":
                case "tsbPrint":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_In"));
                    sURI = GetURIMenu(TypeMenu.Print);
                    item.KeyGesture = new KeyGesture(Key.P, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+P)";
                    break;
                case "mnsImportData":
                case "tsbImportData":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Import__du_lieu"));
                    sURI = GetURIMenu(TypeMenu.ImportData);
                    item.KeyGesture = new KeyGesture(Key.M, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+M)";
                    break;

                case "mnsShowDetail":
                case "tsbShowDetail":
                    item.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Hien_thi__chi_tiet"));
                    sURI = GetURIMenu(TypeMenu.ShowDetail);
                    item.KeyGesture = new KeyGesture(Key.S, ModifierKeys.Control);
                    item.ToolTip = ReplaceAndToEntry(item.Content) + " (Ctrl+S)";
                    break;

                default:
                    break;
            }
            if (sURI != "")
            {
                BitmapImage ico = new BitmapImage();
                ico.BeginInit();
                ico.UriSource = new Uri(sURI);
                ico.EndInit();
                item.Glyph = ico;
            }
        }
        public static void SetShortcutPopupMenu(params Object[] menu)
        {
            if (menu == null) return;
            foreach (object at in menu)
            {
                if (at is ContextMenu)
                {
                    ContextMenu contextMenu = at as ContextMenu;
                    foreach (var itemCM in contextMenu.Items)
                    {
                        if (itemCM is MenuItem)
                        {
                            string sURI = "";
                            MenuItem mnItem = itemCM as MenuItem;
                            switch (mnItem.Name)
                            {
                                case "mnuAdd":
                                case "mnsAdd":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Them"));
                                    sURI = GetURIMenu(TypeMenu.Add);
                                    mnItem.InputGestureText = "Ctrl+N";
                                    break;
                                case "mnuEdit":
                                case "mnsEdit":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Sua"));
                                    sURI = GetURIMenu(TypeMenu.Edit);
                                    mnItem.InputGestureText = "Ctrl+E";
                                    break;
                                case "mnuInherit":
                                case "mnsInherit":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Ke_thu_a"));
                                    sURI = GetURIMenu(TypeMenu.Copy);
                                    mnItem.InputGestureText = "Ctrl+Y";
                                    break;

                                case "mnuView":
                                case "mnsView":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Xem"));
                                    sURI = GetURIMenu(TypeMenu.View);
                                    mnItem.InputGestureText = "Ctrl+W";
                                    break;
                                case "mnuDelete":
                                case "mnsDelete":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Xoa"));
                                    sURI = GetURIMenu(TypeMenu.Delete);
                                    mnItem.InputGestureText = "Ctrl+D";
                                    break;
                                case "mnuListAll":
                                case "mnsListAll":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Liet_ke_tat_ca"));
                                    sURI = GetURIMenu(TypeMenu.ListALL);
                                    mnItem.InputGestureText = "Ctrl+T";
                                    break;
                                case "mnuSysInfo":
                                case "mnsSysInfo":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Thong_tin__he_thong"));
                                    sURI = GetURIMenu(TypeMenu.SysInfo);
                                    mnItem.InputGestureText = "Ctrl+I";
                                    break;
                                case "mnuExportToExcel":
                                case "mnsExportToExcel":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Xuat__Excel"));
                                    sURI = GetURIMenu(TypeMenu.ExportToExcel);
                                    mnItem.InputGestureText = "Ctrl+X";
                                    break;
                                case "mnuApprove":
                                case "mnsApprove":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Duyet"));
                                    sURI = GetURIMenu(TypeMenu.Approve);
                                    mnItem.InputGestureText = "Ctrl+R";
                                    break;
                                case "mnuCancelApprove":
                                case "mnsCancelApprove":
                                    mnItem.Header = L3Resource.rL3("Bo_duyet");
                                    sURI = GetURIMenu(TypeMenu.CancelApprove);
                                    mnItem.InputGestureText = "Ctrl+Q";

                                    break;
                                case "mnuPrint":
                                case "mnsPrint":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_In"));
                                    sURI = GetURIMenu(TypeMenu.Print);
                                    mnItem.InputGestureText = "Ctrl+P";
                                    break;
                                case "mnuImportData":
                                case "mnsImportData":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Import__du_lieu"));
                                    sURI = GetURIMenu(TypeMenu.ImportData);
                                    mnItem.InputGestureText = "Ctrl+M";
                                    break;
                                case "mnuExportToPivotGrid":
                                case "mnsExportToPivotGrid":
                                    mnItem.Header = "Pivot Table";
                                    sURI = GetURIMenu(TypeMenu.PivotGrid);
                                    break;

                                case "mnuCollapse":
                                case "mnsCollapse":
                                    mnItem.Header = L3Resource.rL3("Thu_gon");
                                    sURI = GetURIMenu(TypeMenu.Collapse);
                                    break;

                                case "mnuExpand":
                                case "mnsExpand":
                                    mnItem.Header = L3Resource.rL3("Mo_rongU");
                                    sURI = GetURIMenu(TypeMenu.Expand);
                                    break;
                                    
                                case "mnsExportExcelDirect":
                                case "mnuExportExcelDirect":
                                    mnItem.Header = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("MSG000052"));
                                    sURI = GetURIMenu(TypeMenu.ExportExcelDirect);
                                    break;

                                default:
                                    break;
                            }
                            if (sURI != "")
                            {
                                mnItem.Icon = new Image()
                                {
                                    Source = new BitmapImage(new Uri(sURI, UriKind.RelativeOrAbsolute)),
                                    Height = 16,
                                    Width = 16
                                };
                            }
                        }
                    }
                }
                else if (at is PopupMenu)
                {
                    PopupMenu contextMenu = at as PopupMenu;
                    foreach (var itemCM in contextMenu.Items)
                    {
                        if (itemCM is BarButtonItem)
                        {
                            BarButtonItem mnItem = itemCM as BarButtonItem;
                            SetShortcutItem(mnItem);
                        }
                    }
                }
                else if (at is MainMenuControl)
                {
                    MainMenuControl mainMC = at as MainMenuControl;
                    foreach (var barBI in mainMC.Items)
                    {
                        if (barBI is BarButtonItem)
                        {
                            BarButtonItem barButtonItem = barBI as BarButtonItem;
                            SetShortcutItem(barButtonItem);
                        }
                    }
                }
            }
        }


        #region "Hàm mở rộng"

        public static T FindControlbyName<T>(Control ctrRoot, string name) where T : DependencyObject
        {
            if (ctrRoot == null) return null;
            try
            {
                if (ctrRoot is ContextMenu)
                {
                    var menu = (ContextMenu)ctrRoot;
                    foreach (DependencyObject e in menu.Items)
                    {
                        if (e is MenuItem && ((MenuItem)e).Name == name) return (T)e;
                    }
                    return null;
                }
                else
                {
                    return (T)ctrRoot.FindName(name);
                }

            }
            catch (Exception)
            {
                return null;
            }
        }
        #endregion


        #region "Focus control động"

        private static Queue<object> listControl;

        public static void AddControlInQueue(DependencyObject child)
        {
            if (child == null) return;
            if (child is Window || child is Page)
            {
                listControl.Enqueue(child);
                return;
            }
            DependencyObject parent = LogicalTreeHelper.GetParent(child);
            if (parent is Window || parent is Page)
            {
                listControl.Enqueue(parent);
                return;
            }
            else
            {
                listControl.Enqueue(parent);
                AddControlInQueue(parent);
            }
        }
      
        /// <summary>
        /// Focus vào control nằm trong L3:L3TabControl
        /// </summary>
        /// <param name="ctrl">Control cần Focus</param>
        public static void Focus(FrameworkElement ctrl)
        {
            if (listControl != null) listControl.Clear();
            listControl = new Queue<object>();
            AddControlInQueue(ctrl);
            if (listControl.Count == 0)
            {
                ctrl.Focus();
            }
            try
            {
                StructTab strTab = new StructTab();
                foreach (object item in listControl)
                {
                    if (item is DevExpress.Xpf.Core.DXTabItem)
                        strTab.TabItem = (DevExpress.Xpf.Core.DXTabItem)item;
                    else
                    {
                        if (item is L3TabControl)
                        {
                            strTab.TabControl = (L3TabControl)item;
                            strTab.TabControl.SelectedItem = strTab.TabItem;
                            strTab = new StructTab();
                        }
                    }
                }
                listControl = null;
                Dispatcher.CurrentDispatcher.BeginInvoke((Action)(() =>
                {
                    ctrl.Focus();
                }), DispatcherPriority.Render);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private struct StructTab
        {
            public L3TabControl TabControl;
            public DevExpress.Xpf.Core.DXTabItem TabItem;
        }

        #endregion


    }
}
