using DevExpress.Xpf.Grid;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lemon3.Forms.F12Function
{
    /// <summary>
    /// Interaction logic for SetNameBandUserControl.xaml
    /// </summary>
    public partial class SetNameBandUserControl : UserControl
    {
        public SetNameBandUserControl()
        {
            InitializeComponent();
        }

        private const string TEXT_BOX = "Nhóm mới";

        private bool _IsRenameBand = false;
        public bool IsRenameBand
        {
            get { return _IsRenameBand; }
            set { _IsRenameBand = value; }
        }


        private bool _IsRenameColumn = false;
        public bool IsRenameColumn
        {
            get { return _IsRenameColumn; }
            set { _IsRenameColumn = value; }
        }




        private FunctionF12 _FunctionF12
        {
            get { return (this.Parent as Grid).Parent as FunctionF12; }
        }





        private void HandleBandAndColumn()
        {
            if (String.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Đặt tên cho Band", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Visibility = System.Windows.Visibility.Visible;
                return;
            }

            if (IsRenameBand) // Rename band
            {
                _FunctionF12.BandChoose.Header = txtName.Text;
            }
            else if (IsRenameColumn)  // Rename column
            {
                _FunctionF12.ColumnChoose.Header = txtName.Text;
            }
            else // new band
            {
                GridControlBand band = new GridControlBand();
                band.Header = txtName.Text;
                band.Name = "A" + Guid.NewGuid().ToString().Replace("-", "");
                band.HorizontalHeaderContentAlignment = System.Windows.HorizontalAlignment.Center;


                if (_FunctionF12.tdbg.Bands.Count == 0)
                {
                    foreach (var col in _FunctionF12.tdbg.Columns)
                    {
                        band.Columns.Add(col);
                        col.Visible = false;
                    }
                }

                if (_FunctionF12.BandChoose != null)
                {
                    // Chuyển toàn bộ cột sang band mới nếu ko có band con
                    if (_FunctionF12.BandChoose.Bands.Count == 0)
                    {
                        _FunctionF12.BandChoose.Columns.ToList().ForEach(fe =>
                            {
                                _FunctionF12.BandChoose.Columns.Remove(fe);
                                band.Columns.Add(fe);
                            });
                    }
                    _FunctionF12.BandChoose.Bands.Add(band);

                }
                else
                {
                    _FunctionF12.tdbg.Bands.Add(band);
                }
            }

            ResetValue();
        }

        private void ResetValue()
        {
            lbName.Content = "Tên nhóm";
            IsRenameBand = false;
            IsRenameColumn = false;
            txtName.Text = TEXT_BOX;
        }

        private void UserControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if ((sender as SetNameBandUserControl).Visibility == System.Windows.Visibility.Visible)
            {
                if (IsRenameBand)
                    txtName.Text = _FunctionF12.BandChoose.Header.ToString();
                else if (IsRenameColumn)
                {
                    lbName.Content = "Tên cột";
                    txtName.Text = (_FunctionF12.ColumnChoose.Header != null ? _FunctionF12.ColumnChoose.Header.ToString() : _FunctionF12.ColumnChoose.FieldName);
                }
                else
                    txtName.Text = TEXT_BOX;

                // Set focus
                this.Dispatcher.BeginInvoke((Action)delegate
                {
                    Keyboard.Focus(txtName);
                }, DispatcherPriority.Render);
            }
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = System.Windows.Visibility.Hidden;
            HandleBandAndColumn();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ResetValue();
            this.Visibility = System.Windows.Visibility.Hidden;
        }

    }
}
