using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Docking;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Lemon3.Controls.DevExp.Layout
{
    public class L3SetLanguageForLayoutDynamic
    {
        public static void SetLanguage(DependencyObject ctr, object sCaption)
        {
            if (ctr == null) return;
            if (ctr is Label)
            {
                ((Label)ctr).Content = sCaption;
            }
            if (ctr is GroupBox)
            {
                ((GroupBox)ctr).Header = sCaption;
            }
            else if (ctr is GridColumn)
            {
                 ((GridColumn)ctr).Header = sCaption;
            }
            else if (ctr is BarItem)
            {
                ((BarItem)ctr).Content = sCaption;
            }
            else if (ctr is BarButtonItem)
            {
                ((BarButtonItem)ctr).Content = sCaption;
            }
            else if (ctr is CheckEdit)
            {
                ((CheckEdit)ctr).Content = sCaption;
            }
            else if (ctr is L3SimpleButton)
            {
                ((L3SimpleButton)ctr).Content = sCaption;
            }
            else if (ctr is RadioButton)
            {
                ((RadioButton)ctr).Content = sCaption;
            }
            else if (ctr is LayoutPanel)
            {
                ((LayoutPanel)ctr).Caption = sCaption;
            }
            else if (ctr is TextBlock)
            {
                ((TextBlock)ctr).Text = Lemon3.Functions.L3ConvertType.L3String( sCaption);
            }
        }

        public static void SetLanguage(L3LookUpEdit tdbc, string Column, string sCaption)
        {
            if (tdbc != null) tdbc.SetCaptionColumn(Column, sCaption);
        }
        public static void SetLanguage(L3LookUpEditSettings tdbd, string Column, string sCaption)
        {
            if (tdbd != null) tdbd.SetCaptionColumn(Column, sCaption);
        }

    }
}
;