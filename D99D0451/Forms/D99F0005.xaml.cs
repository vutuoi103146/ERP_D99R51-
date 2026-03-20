using Lemon3.Controls.DevExp;
using Lemon3.Resources;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for D99F0006.xaml
    /// </summary>
    public partial class D99F0005 : L3Window
    {
        // Fields...
        private string _LastModifyDateValue;
        private string _LastModifyUserValue;
        private string _CreateDateValue;
        private string _CreateUserValue;

        public string CreateUserValue
        {
            set
            {
                _CreateUserValue = value;
            }
        }


        public string CreateDateValue
        {
            set
            {
                _CreateDateValue = value;
            }
        }


        public string LastModifyUserValue
        {
            set
            {
                _LastModifyUserValue = value;
            }
        }

        public string LastModifyDateValue
        {
            set
            {
                _LastModifyDateValue = value;
            }
        }
        
        public D99F0005()
        {
            InitializeComponent();
            
        }

        private void Loadlanguage()
        {
            this.Title = L3Resource.rL3("Thong_tin_he_thong");
            btnClose.Content = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Do_ng"));
            lblCreateDate.Content = L3Resource.rL3("Ngay_tao"); ;
            lblCreateUserID.Content = L3Resource.rL3("Nguoi_tao"); ;
            lblLastModifyDate.Content = L3Resource.rL3("Ngay_cap_nhat_cuoi_cung"); ;
            lblLastModifyUserID.Content = L3Resource.rL3("Nguoi_cap_nhat_cuoi_cung"); ;
        }
        private void L3Window_Loaded(object sender, RoutedEventArgs e)
        {
            Loadlanguage();
            txtCreateDate.Text = _CreateDateValue;
            txtCreateUserID.Text = _CreateUserValue;
            txtLastModifyDate.Text = _LastModifyDateValue;
            txtLastModifyUserID.Text = _LastModifyUserValue;
            btnClose.SetImage(ImageType.Close);
            L3Control.ReadOnlyControlALL(true, grid1);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
