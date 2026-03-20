using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.Controls.DevExp
{
   public class L3SpinEdit: SpinEdit
    {

        public L3SpinEdit() : base()
        {
            
        }
        public void InputPercent(string sCustomFormat, bool sign, bool showZero, int iPrecision, int iScale)
        {
            InputNumber(sCustomFormat, sign, showZero, iPrecision, iScale);
        }

        public void InputPercent(bool sign, bool showZero, int iPrecision, int iScale)
        {
            InputPercent("P2", sign, showZero, iPrecision, iScale);
        }

        public void InputNumber(string sCustomFormat, bool sign, bool showZero, int iPrecision, int iScale)
        {
             L3NumberFormat.InputNumber(sCustomFormat, sign, showZero,iPrecision,iScale, this);
             _NumberFormat = sCustomFormat; 
        }
        // Fields...
        private string _NumberFormat ="";

        public string NumberFormat
        {
            get { return _NumberFormat; }
        }
        
        public void InputNumber288(string sCustomFormat, bool sign, bool showZero)
        {
            InputNumber(sCustomFormat, sign, showZero, 28, 8);

        }
    }
}
