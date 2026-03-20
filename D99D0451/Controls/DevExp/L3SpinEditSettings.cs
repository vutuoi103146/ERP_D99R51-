using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Editors.Helpers;

namespace Lemon3.Controls.DevExp
{
    public class L3SpinEditSettings : SpinEditSettings
    {
        private string sCustomFormat;
        private bool sign;
        private bool showZero;
        private int iPrecision;
        private int iScale;
        public L3SpinEditSettings(GridColumn column ,string sCustomFormat, bool sign, bool showZero, int iPrecision, int iScale )
            : base()
        { 
            var eshA = EditSettingsHorizontalAlignment.Right;
            if (column.EditSettings != null)
                eshA = column.EditSettings.HorizontalContentAlignment;
            column.EditSettings = null;
            HorizontalContentAlignment = eshA;
            AllowDefaultButton = false;
            this.sCustomFormat = sCustomFormat;
            this.sign = sign;
            this.showZero = showZero;
            this.iPrecision = iPrecision;
            this.iScale = iScale;
            this.Mask = sCustomFormat;
        }

       
        

        public SpinEdit spinEdit;

        public override IBaseEdit CreateEditor(bool assignEditorSettings, IDefaultEditorViewInfo defaultViewInfo,
            EditorOptimizationMode optimizationMode)
        {
            var editor = base.CreateEditor(assignEditorSettings, defaultViewInfo, optimizationMode);
            if (editor is SpinEdit)
            {
                spinEdit = (SpinEdit)editor;
                L3NumberFormat.InputNumber(sCustomFormat, sign, showZero, iPrecision, iScale, (SpinEdit)editor);
            }
            return editor;
        }
    }
}
