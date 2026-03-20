using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using Lemon3.Styles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lemon3.Templates
{
    public class S3DataTemplate
    {
        public string Text {get;set;}
        public double FontSize { get; set; }
        public int RowIndex { get; set; }
        public int ColumnIndex { get; set; }
        public TextStyle? Style { get; set; }
    }
    public enum TextStyle
    {
        Normal,
        Bold,
        Underline,
        Italic,
        BoldAndUnderline,
        BoldAndItalic,
        UnderlineAndItalic,
        BoldAndUnderlineAndItalic,
    }
    public class L3HelpDataTemplate
    {
        private const string sDataTemplateURI = "/D99D0451;component/Templates/Lemon3Templates.xaml";  //Đường dẫn file xaml chuẩn 
        private List<S3DataTemplate> lstTemplate;
        // Fields...
        private Color _BackgroundColor;

        public Color BackgroundColor
        {
            set
            {
                _BackgroundColor = value;
            }
        }
        
        public L3HelpDataTemplate()
        {
            _BackgroundColor = Colors.LightGray;
            lstTemplate = new List<S3DataTemplate>();

        }
        public void AddText(string sText, double fontSize, int rowIndex, int columnIndex,TextStyle style)
        {
            var temp = new S3DataTemplate();
            temp.ColumnIndex = columnIndex;
            temp.RowIndex = rowIndex;
            temp.FontSize = fontSize;
            temp.Text = sText;
            temp.Style = style;
            AddText(temp);
        }
        public void AddText(S3DataTemplate temp)
        {
            lstTemplate.Add(temp);
        }
        private double SumWidthColumn(GridControl tdbg)
        {
            double sum = 0;
            foreach (GridColumn col in tdbg.Columns)
            {
                if (col.Visible) sum += col.Width.Value;
            }
            return sum;
        }
        public DataTemplate CreateDataTemplate(GridControl tdbg)
        {
            DataTemplate template = new DataTemplate();
            var gridMaster = new FrameworkElementFactory(typeof(Grid));

            if (tdbg != null) gridMaster.SetValue(Grid.WidthProperty, SumWidthColumn(tdbg));

            int maxRowIndex = lstTemplate.Max(t => t.RowIndex);
            int maxColumnIndex = lstTemplate.Max(t => t.ColumnIndex);

            for (int row = 0; row <= maxRowIndex; row++)
            {
                gridMaster.AppendChild(new FrameworkElementFactory(typeof(RowDefinition)));
            }
            for (int row = 0; row <= maxColumnIndex; row++)
            {
                gridMaster.AppendChild(new FrameworkElementFactory(typeof(ColumnDefinition)));
            }

            foreach (S3DataTemplate element in lstTemplate)
            {
                var textEdit = new FrameworkElementFactory(typeof(TextEdit));
                textEdit.SetBinding(TextEdit.TextProperty, new System.Windows.Data.Binding("Text"));
                textEdit.SetValue(TextEdit.TextWrappingProperty, TextWrapping.Wrap);
                textEdit.SetValue(TextEdit.BackgroundProperty, new SolidColorBrush(_BackgroundColor));
                textEdit.SetValue(TextEdit.TextProperty, element.Text);
                textEdit.SetValue(Grid.RowProperty, element.RowIndex);
                textEdit.SetValue(Grid.ColumnProperty, element.ColumnIndex);
                textEdit.SetValue(TextEdit.FontSizeProperty, element.FontSize);
                if (element.Style != null)
                {
                    switch (element.Style)
                    {
                        case  TextStyle.Bold:
                            textEdit.SetValue(TextEdit.FontWeightProperty, FontWeights.Bold);
                            break;
                        case TextStyle.Underline:
                            textEdit.SetValue(TextEdit.TextDecorationsProperty, TextDecorations.Underline);
                            break;
                        case TextStyle.Italic:
                            textEdit.SetValue(TextEdit.FontStyleProperty, FontStyles.Italic);
                            break;
                        case TextStyle.BoldAndUnderline:
                            textEdit.SetValue(TextEdit.FontWeightProperty, FontWeights.Bold);
                            textEdit.SetValue(TextEdit.TextDecorationsProperty, TextDecorations.Underline);
                            break;
                        case TextStyle.BoldAndItalic:
                            textEdit.SetValue(TextEdit.FontWeightProperty, FontWeights.Bold);
                            textEdit.SetValue(TextEdit.FontStyleProperty, FontStyles.Italic);
                            break;
                        case TextStyle.UnderlineAndItalic:
                            textEdit.SetValue(TextEdit.TextDecorationsProperty, TextDecorations.Underline);
                            textEdit.SetValue(TextEdit.FontStyleProperty, FontStyles.Italic);
                            break;
                        case TextStyle.BoldAndUnderlineAndItalic:
                            textEdit.SetValue(TextEdit.FontWeightProperty, FontWeights.Bold);
                            textEdit.SetValue(TextEdit.TextDecorationsProperty, TextDecorations.Underline);
                            textEdit.SetValue(TextEdit.FontStyleProperty, FontStyles.Italic);
                            break;
                        default:
                            break;
                    }
                }
                gridMaster.AppendChild(textEdit);
            }
            template.VisualTree = gridMaster;
            return template;
        }
        public DataTemplate CreateDataTemplate()
        {
            return CreateDataTemplate(null);
        }

        public static DataTemplate GetDataTemplate(string sDataTemplateName)
        {
            ResourceDictionary myresourcedictionary = L3Styles.GetResourceDictionary(sDataTemplateURI);
            if (myresourcedictionary != null)
            {
                return GetDataTemplateName(myresourcedictionary, sDataTemplateName);
            }
            else
            {
                return null;
            }
        }

        public static DataTemplate GetDataTemplateName(ResourceDictionary rs, string sDataTemplateName)
        {
            try
            {
                return (DataTemplate)rs[sDataTemplateName];
            }
            catch (Exception)
            {
                return null;
            }
        }
        
    }
}
