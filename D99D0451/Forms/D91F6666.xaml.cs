using DevExpress.Xpf.Core;
using Lemon3.Controls.DevExp;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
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
using System.Xml;

namespace Lemon3.Forms
{
    /// <summary>
    /// Interaction logic for D91F6666.xaml
    /// </summary>
    public partial class D91F6666 : L3Window
    {
        public Lemon3.Controls.DevExp.Layout.L3LayoutDynamic L3LayoutDynamic { get; set; }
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
        public D91F6666()
        {
            InitializeComponent();
        }

        private void btnChon_Click(object sender, RoutedEventArgs e)
        {
            _FormID = tdbcLayout.ReturnValue();
            this.Close();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            _FormID = "";
            this.Close();
        }
        private void Previewlayout()
        {
            if (chkPreview.IsChecked != true)
            {
                row2.Height = new GridLength(0);
                col4.Width = new GridLength(0);
                this.SizeToContent = System.Windows.SizeToContent.WidthAndHeight;
                return;
            }
            row2.Height = new GridLength(570);
            col4.Width = new GridLength(550);

            Object oCtrl = L3LayoutDynamic.GetContentControl(tdbcLayout.ReturnValue(), false);
            L3UserControl _UserControlContent = (L3UserControl)oCtrl;
            if (_UserControlContent != null)
            {
                Lemon3.Controls.DevExp.Layout.L3LayoutDynamic.SetContentForFrame(frmContent, _UserControlContent);
            }
            this.SizeToContent = System.Windows.SizeToContent.WidthAndHeight;
        }
        #region Window_Loaded
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            btnClose.SetImage(ImageType.Close);
            btnChon.SetImage(ImageType.Apply);
            L3DataSource.LoadDataSource(tdbcLayout, L3LayoutDynamic.SQLStoreD91P6666(1), true);
            chkPreview.IsChecked =L3ConvertType.L3Bool(D99D0041.D99C0007.GetOthersSetting("D99", "D99D0451", "PreviewLayout", "0"));
            if (L3LayoutDynamic.FormID != "") tdbcLayout.EditValue = L3LayoutDynamic.FormID;
            //Previewlayout();
          
            tdbcLayout.Focus();
        }
        private void ResiForm()
        {
            if (chkPreview.IsChecked == true) return;

        }
        #endregion

        private void L3Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            D99D0041.D99C0007.SaveOthersSetting("D99", "D99D0451", "PreviewLayout", L3ConvertType.L3Bool(chkPreview.IsChecked).ToString());
        }


        private void chkPreview_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            Previewlayout();
        }

        private void tdbcLayout_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            Previewlayout();
        }
    }
}
