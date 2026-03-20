using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.Controls.DevExp
{
    public class L3DateEdit : DateEdit
    {
        public L3DateEdit() : base()
        {
            InputDate("dd/MM/yyyy");
        }

        public void InputDate(string numberFormat)
        {
            this.Mask = numberFormat;
            this.MaskType = DevExpress.Xpf.Editors.MaskType.DateTime;
            this.DisplayFormatString = this.Mask;
            this.MaskUseAsDisplayFormat = true;
            this.MouseDoubleClick += L3DateEdit_MouseDoubleClick;
        }
        void L3DateEdit_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (this.IsReadOnly) return;
            if (!this.IsEnabled) return;
            if (this.Text == "" || this.EditValue == null) this.EditValue = DateTime.Now;

        }
    }
}
