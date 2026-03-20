using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid.LookUp;
using DevExpress.Xpf.Editors.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Data;
using System.Globalization;
using DevExpress.Xpf.Grid;
using System.Windows.Input;
using DevExpress.Xpf.Editors;
using System.Text.RegularExpressions;

namespace Lemon3.Controls.DevExp
{
    public class L3TextEditSettings : TextEditSettings
    {
        // override te
        private bool sign = false;

        private string sNumberFormat;
        private GridControl devGrid;
        private bool ShowZero;
        private TableView tbl;
        private TextEdit text;
        public L3TextEditSettings(GridControl devGrid, string sNumberFormat, bool sign, bool ShowZero)
        {
            this.devGrid = devGrid;
            this.sNumberFormat = sNumberFormat;
            this.sign = sign;
            this.ShowZero = ShowZero;
            tbl = (TableView) devGrid.View;
        }
 
        public override IBaseEdit CreateEditor(bool assignEditorSettings, IDefaultEditorViewInfo defaultViewInfo,
            EditorOptimizationMode optimizationMode)
        {
            var editor = base.CreateEditor(assignEditorSettings, defaultViewInfo, optimizationMode);
            if (editor is TextEdit)
            {
                ((TextEdit) editor).MaskType = MaskType.RegEx;
                ((TextEdit) editor).Mask = "\\d+";
                ((TextEdit) editor).AllowNullInput = !ShowZero;
//              
                ((TextEdit) editor).EditValueChanging += EditValueChanged;
            }
            return editor;
        }

        public bool IsNumber(string pText)
        {
            if (sign)
            {
                var regex = new Regex("-");
                return regex.IsMatch(pText);
            }
            else
            {
                return false;
            }
        }


        private void textEditSettings_KeyDown(object sender, KeyEventArgs e)
        {
            var text = sender as TextEdit;
            var displayText = text.DisplayText;
            if (sign)
                if (e.Key == Key.Subtract)
                    text.EditValue = displayText;
        }

        protected override void OnGotFocus(RoutedEventArgs e)
        {
            base.OnGotFocus(e);
            MaskType = MaskType.RegEx;
            Mask = "\\d+";
        }

        private void EditValueChanged(object sender, EditValueChangingEventArgs e)
        {
            text = (TextEdit) sender;
            var s = e.OldValue;
            if (e.NewValue != null && e.NewValue.ToString() != "")
                {
                    var check = IsNumber(e.NewValue.ToString());
                    if (check)
                    {
                        e.Handled = true;
                        e.IsCancel = true;

                        // e.NewValue =  e.NewValue.ToString().Replace('-', '');
                    }
                    else
                    {
                        text.MaskType = MaskType.Numeric;
                        text.Mask = "n2";
                    }
                }
        }
    }
}
