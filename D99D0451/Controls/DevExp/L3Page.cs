using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace Lemon3.Controls.DevExp
{
    public class L3InfoPage
    {
        public int Height = 680;
        public int Width = 1024;
    }
    public abstract class L3Page : Page
    {
        protected bool? IsL3Window = null; //Biến để biết Windows cha là Form/Windows/L3Winodw : Nếu là L3WWindow thì OnKeyDown không làm gì cả
        public L3InfoPage ContentForL3Page;
        /// <summary>
        /// Gán Title, Width, Height để Desktop khởi tạo Form có giá trị tương ứng.
        /// </summary>
        public abstract void SetContentForL3Page();
        public L3Page()
            : base()
        {
            try
            {
                ThemeManager.SetTheme(this, L3WpfConst.L3Theme);
                this.FontFamily = new FontFamily("MS Sans Serif");  //12/05/2022 LEANHVU: StyleWindows -> không set được mặc định Font ->Lỗi chạy trên Desktop không lấy được Font 
                //this.FontSize = 9;
                this.Style = Lemon3.Styles.L3Styles.StyleWindows();
            }
            catch (Exception)
            { }
            GridControlLocalizer.Active = new L3GridControlLocalizer();
            EditorLocalizer.Active = new L3EditorLocalizer();
            ContentForL3Page = new L3InfoPage();
            SetContentForL3Page();
            this.Loaded += L3Page_Loaded;
            this.PreviewMouseWheel+=L3Page_PreviewMouseWheel;
        }
           
        private bool bReLoaded = false;
        void L3Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (bReLoaded) return;
            SetEventClosing();
            SetZoom();
            bReLoaded = true;
        }

        private void SetZoom()
        {
            var grid = FindVisualChild<Grid>(this);
            if (grid != null)
            {
                _scaleTransform = new ScaleTransform(1.0, 1.0);
                grid.LayoutTransform = _scaleTransform;
            }
        }
        void L3Page_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_scaleTransform == null)
                return;

            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                double zoom = e.Delta > 0 ? ZoomStep : -ZoomStep;
                double newScale = Clamp(_scaleTransform.ScaleX + zoom, MinZoom, MaxZoom);
                _scaleTransform.ScaleX = newScale;
                _scaleTransform.ScaleY = newScale;
                e.Handled = true;
            }
        }
        private ScaleTransform _scaleTransform = null;
        private const double ZoomStep = 0.1;
        private const double MinZoom = 0.5;
        private const double MaxZoom = 3.0;
        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                T typedChild = child as T;
                if (typedChild != null)
                    return typedChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
        public static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
        private void SetEventClosing()
        {
            try
            {
                Object frm = GetFormOrWWindow(this);
                //Các Page viết trong Windows
                if (frm is Window)
                {
                    Window frmParent = (Window)frm;
                    frmParent.Closing += frmParent_Closing;
                }
                //Các màn hình gọi từ Desktop.
                else if (frm is System.Windows.Forms.Form)
                {
                    System.Windows.Forms.Form frmParent = (System.Windows.Forms.Form)frm;
                    frmParent.FormClosing += frmParent_FormClosing;
                }
            }
            catch (Exception ex)
            {
                Lemon3.IO.L3LogFile.WriteLogFile(ex.Message);
            }
        }
        void frmParent_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            e.Cancel = CancelPageClosing();
        }
        public virtual bool CancelPageClosing()
        {
            return false;
        }

        void frmParent_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = CancelPageClosing();
        }
        public  bool SetOwnerForPage(L3Page parent, L3Window frmChild)
        {
            try
            {
                Object frm = GetFormOrWWindow(parent);
                if (frm is System.Windows.Forms.Form)
                {
                    System.Windows.Forms.Form f =( System.Windows.Forms.Form)frm;
                    var helper = new System.Windows.Interop.WindowInteropHelper(frmChild);
                    helper.Owner = f.Handle;   // this = Form WinForms
                }
                else if (frm is L3Window)
                {
                    L3Window frmParent = (L3Window)frm;
                    frmChild.Owner = frmParent;
                }
                return true;
            }
            catch (Exception ex)
            {
                Lemon3.Messages.L3Msg.MyMsg("Error: " + ex.Message);
                return false;
            }
        }
        private Object GetFormOrWWindow(L3Page page)
        {
            HwndSource wpfHandle = PresentationSource.FromVisual(page) as HwndSource;
            if (wpfHandle != null)
            {
                System.Windows.Forms.Control ctrl = System.Windows.Forms.Control.FromChildHandle(wpfHandle.Handle);
                if (ctrl is ElementHost)
                {
                    ElementHost host = (ElementHost)ctrl;
                    return GetForm(host);
                }
                else
                {
                    return GetWindow(page);
                }
            }
            else
            {
                return null;
            }
        }
        private DependencyObject GetWindow(DependencyObject ctrl)
        {
            DependencyObject chi = VisualTreeHelper.GetParent(ctrl);
            if (chi is Window)
            {
                return chi;
            }
            else
            {
                if (chi == null) return null;
                return GetWindow(chi);
            }
        }
        private Object GetForm(ElementHost host)
        {
            return host.Parent;
        }
        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (IsL3Window == null)
                IsL3Window = L3Control.GetL3Window(this) is L3Window;
            if (IsL3Window == true) return;
            if (e.Key == Key.Enter)
            {
                TraversalRequest tRequest = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement keyboardFocus = Keyboard.FocusedElement as UIElement;

                if (keyboardFocus != null)
                {
                    keyboardFocus.MoveFocus(tRequest);
                }

                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        public void SetBackColorObligatory(Control[] control, GridColumn[] gridColumn)
        {
            L3Control.SetBackColorObligatory(control);
            L3GridControl.SetBackColorObligatory(gridColumn);
        }
        public bool _ReSizeMode = false;


        public bool ReSizeMode
        {
            set
            {
                _ReSizeMode = value;
            }
            get
            {
                return _ReSizeMode;
            }
        }


        public bool _FullScreen = false;


        public bool FullScreen
        {
            set
            {
                _FullScreen = value;
            }
            get
            {
                return _FullScreen;
            }
        }

    }
}
