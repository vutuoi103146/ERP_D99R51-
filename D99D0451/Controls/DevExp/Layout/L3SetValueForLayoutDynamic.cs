using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Lemon3.Controls.DevExp.Layout
{
    public class L3SetValueControl
    {
        public static void SetValue(DependencyObject ctr, object value  )
        {
            if (ctr == null) return;
            if (ctr is BaseEdit)
            {
                ((BaseEdit)ctr).EditValue = value;
            }
        }
        public static object GetValue(DependencyObject ctr)
        {
            if (ctr == null) return null;
            if (ctr is BaseEdit)
            {
               return ((BaseEdit)ctr).EditValue ;
            }
           return null;
        }

    }
}
