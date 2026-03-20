using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.ConditionalFormatting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Lemon3.Controls.DevExp
{
    class L3GridControlTrigger
    {
        #region Style Triger
        private const string _ColumnStyle = "StyleExcel";

        private static L3GridControl _TDBG;
        private static List<DataTriggerCustom> _ListTriggerRowCompare;
        private static List<DataTriggerCustom> _ListTriggerCellCompare;
        private static List<MultiDataTriggerCustom> _ListMultiTriggerCellCompare;
        private static List<FormatConditionCustom> _ListFormatConditionCompare;
        private static Style _StyleRowDefault;
        private static Style _StyleCellDefault;
        private static List<FormatConditionBase> _FormatConditionCollectionDefault;
        private static bool _bFirst = true;


        public void GridFormat(L3GridControl tdbg)
        {
            if (tdbg == null) return;
            //if (tdbg.Columns.FirstOrDefault(f => f.FieldName == _ColumnStyle) == null) return;
            ResetNewGrid(tdbg);
            TableView tableView = tdbg.View as TableView;
            if (tableView == null) return;
            if (tdbg.ItemsSource == null) return;
            DataTable dt = tdbg.ItemsSource as DataTable;
            if (dt == null) return;
            if (!dt.Columns.Contains(_ColumnStyle)) return;

            var allStyle = dt.AsEnumerable()
                .Where(w => w[_ColumnStyle] is string)
                .GroupBy(gb => gb[_ColumnStyle])
                .Select(s => s.Key).ToList();
            allStyle.RemoveAll(rm => rm == "");

            if (allStyle.Count == 0) return;



            Style styleRowControl = new Style();
            styleRowControl.TargetType = typeof(RowControl);

            Style styleCellEditor = new Style();
            styleCellEditor.TargetType = typeof(LightweightCellEditor);

            if (_ListTriggerRowCompare == null) _ListTriggerRowCompare = new List<DataTriggerCustom>();
            if (_ListTriggerCellCompare == null) _ListTriggerCellCompare = new List<DataTriggerCustom>();
            if (_ListMultiTriggerCellCompare == null) _ListMultiTriggerCellCompare = new List<MultiDataTriggerCustom>();
            if (_ListFormatConditionCompare == null) _ListFormatConditionCompare = new List<FormatConditionCustom>();
            if (_FormatConditionCollectionDefault == null) _FormatConditionCollectionDefault = new List<FormatConditionBase>();

            if (_bFirst)
            {
                _StyleRowDefault = tableView.RowStyle;
                _StyleCellDefault = tableView.CellStyle;
                _FormatConditionCollectionDefault.AddRange(tableView.FormatConditions.ToList());
                _bFirst = false;
            }

            // Thiết lập lại style mặc định
            SetStyleRowDefault(styleRowControl);
            SetStyleCellDefault(styleCellEditor);
            SetFormatConditionCollectionDefault(tableView);


            // Bổ sung thêm trigger cũ RowStyle
            foreach (DataTriggerCustom triggerOldToAdd in _ListTriggerRowCompare)
            {
                styleRowControl.Triggers.Add(triggerOldToAdd.GetDataTrigger());
            }
            // Bổ sung thêm trigger cũ CellStyle
            foreach (MultiDataTriggerCustom triggerOldToAdd in _ListMultiTriggerCellCompare)
            {
                styleCellEditor.Triggers.Add(triggerOldToAdd.GetMultiDataTrigger());
            }
            // Bổ sung thêm Format Condition cũ TableView
            foreach (FormatConditionCustom formatCCOldToAdd in _ListFormatConditionCompare)
            {
                tableView.FormatConditions.Add(formatCCOldToAdd.GetFormatCondition());
            }


            foreach (var cellStyleValue in allStyle)
            {
                string sCellStyleValue = cellStyleValue.ToString();
                string[] saStyleSplit = sCellStyleValue.Split(';');

                List<string> lsColStyle = new List<string>();
                foreach (string sStyle in saStyleSplit)
                {
                    bool bIsHasFormatColumn = false;

                    if (sStyle.Replace(" ", "").IndexOf('(') > 0) bIsHasFormatColumn = true;

                    if (bIsHasFormatColumn) lsColStyle.Add(sStyle);
                    else FormatRow(tdbg, tableView, sStyle, sCellStyleValue, styleRowControl); // Đổ style row trước
                    //bFirst = false;
                }
                foreach (string sCellCol in lsColStyle)
                {
                    FormatCell(tableView, sCellCol, sCellStyleValue, styleCellEditor); // Đổ style cột sau
                }
            }




            if (styleRowControl.Triggers.Count != 0) tableView.RowStyle = styleRowControl;
            if (styleCellEditor.Triggers.Count != 0) tableView.CellStyle = styleCellEditor;
        }

        private void ResetNewGrid(L3GridControl tdbg)
        {
            if (_TDBG != tdbg)
            {
                _ListTriggerRowCompare = null;
                _ListTriggerCellCompare = null;
                _ListMultiTriggerCellCompare = null;
                _ListFormatConditionCompare = null;
                _StyleRowDefault = null;
                _StyleCellDefault = null;
                _FormatConditionCollectionDefault = null;
                _bFirst = true;
                _TDBG = tdbg;
            }
        }

        private void FormatRow(L3GridControl tdbg, TableView tableView, string sStyle, string sCellStyleValue, Style styleRowControl)
        {
            DataTrigger trigger = new DataTrigger();
            trigger.Binding = new Binding() { Path = new PropertyPath(String.Format("Row.{0}", _ColumnStyle)) };
            trigger.Value = sCellStyleValue;


            DataTriggerCustom triggerCompare = new DataTriggerCustom(String.Format("Row.{0}", _ColumnStyle), sCellStyleValue);




            string sCell = sStyle.Replace(" ", "").Replace("(", "").Replace(")", "");
            string[] sCellSplit = sCell.Split(',');

            SetterCustom setterCustomCompare = null;

            if (sCellSplit[0].Contains("B"))
            {
                trigger.Setters.Add(NewSetterProperty(RowControl.FontWeightProperty, FontWeights.Bold, out setterCustomCompare));
                triggerCompare.Setters.Add(setterCustomCompare);
            }
            if (sCellSplit[0].Contains("I"))
            {
                trigger.Setters.Add(NewSetterProperty(RowControl.FontStyleProperty, FontStyles.Italic, out setterCustomCompare));
                triggerCompare.Setters.Add(setterCustomCompare);
            }
            if (sCellSplit[0].Contains("U"))
            {
                SetCellUnderline(tableView, _ColumnStyle, sCellStyleValue);
            }

            if (sCellSplit.Length >= 2)
            {
                if (sCellSplit[1] != "") // màu chữ
                {
                    trigger.Setters.Add(NewSetterProperty(RowControl.ForegroundProperty, new BrushConverter().ConvertFromString(sCellSplit[1]), out setterCustomCompare));
                    triggerCompare.Setters.Add(setterCustomCompare);
                }
                if (sCellSplit.Length >= 3)
                {
                    if (sCellSplit[2] != "") // màu nền
                    {
                        trigger.Setters.Add(NewSetterProperty(RowControl.BackgroundProperty, new BrushConverter().ConvertFromString(sCellSplit[2]), out setterCustomCompare));
                        triggerCompare.Setters.Add(setterCustomCompare);
                    }
                }
            }

            DataTriggerCustom triggerExist = _ListTriggerRowCompare.FirstOrDefault(fd => fd.Equals(triggerCompare));
            if (triggerExist == null)
            {
                _ListTriggerRowCompare.Add(triggerCompare);
                styleRowControl.Triggers.Add(trigger);
            }
        }
        private Setter NewSetterProperty(DependencyProperty property, object value, out SetterCustom setterCustom)
        {
            setterCustom = new SetterCustom(property, value);

            Setter setter = new Setter();
            setter.Property = property;
            setter.Value = value;
            return setter;
        }
        private void SetCellUnderline(TableView tableView, string columnStyle, string sCellStyleValue, string columnSetStyle = "")
        {
            string expression = String.Format("[{0}] = '{1}'", columnStyle, sCellStyleValue);

            FormatCustom formatCustom = new FormatCustom();
            TextDecorationCustom textDecorationCustom = new TextDecorationCustom();
            textDecorationCustom.Location = TextDecorationLocation.Underline;
            formatCustom.TextDecorations.Add(textDecorationCustom);

            FormatConditionCustom formatConditionCustomCompare = new FormatConditionCustom();
            formatConditionCustomCompare.Expression = expression;
            formatConditionCustomCompare.Format = formatCustom;
            if (columnSetStyle != "") formatConditionCustomCompare.FieldName = columnSetStyle;



            Format format = new Format();
            TextDecorationCollection textDecorationCollection = new TextDecorationCollection();
            textDecorationCollection.Add(new TextDecoration() { Location = TextDecorationLocation.Underline }); // thiết lập underline
            format.TextDecorations = textDecorationCollection;

            FormatCondition formatCondition = new FormatCondition();
            formatCondition.Expression = expression;
            formatCondition.Format = format;
            if (columnSetStyle != "") formatCondition.FieldName = columnSetStyle;

            FormatConditionCustom formatCCExist = _ListFormatConditionCompare.FirstOrDefault(fd => fd.Equals(formatConditionCustomCompare));
            if (formatCCExist == null)
            {
                _ListFormatConditionCompare.Add(formatConditionCustomCompare);
                tableView.FormatConditions.Add(formatCondition);
            }
        }

        private void FormatCell(TableView tableView, string sStyleCol, string sCellStyleValue, Style styleCellEditor)
        {
            string[] sCellSplit = sStyleCol.Replace(" ", "").Replace("(", ",").Replace(")", ",").Split(',');

            MultiDataTrigger multiDataTrigger = new MultiDataTrigger();

            MultiDataTriggerCustom multiDataTriggerCompare = new MultiDataTriggerCustom();
            ConditionCustom conditionCompare = null;

            multiDataTrigger.Conditions.Add(NewCondition(new PropertyPath("Column.FieldName"), sCellSplit[0], out conditionCompare));
            multiDataTriggerCompare.Conditions.Add(conditionCompare);
            multiDataTrigger.Conditions.Add(NewCondition(new PropertyPath(String.Format("RowData.Row.{0}", _ColumnStyle)), sCellStyleValue, out conditionCompare));
            multiDataTriggerCompare.Conditions.Add(conditionCompare);

            SetterCustom setterCustomCompare = null;
            if (sCellSplit.Length >= 2)
            {
                if (sCellSplit[1].Contains("B"))
                {
                    multiDataTrigger.Setters.Add(NewSetterProperty(TextBlock.FontWeightProperty, FontWeights.Bold, out setterCustomCompare));
                    multiDataTriggerCompare.Setters.Add(setterCustomCompare);
                }
                if (sCellSplit[1].Contains("I"))
                {
                    multiDataTrigger.Setters.Add(NewSetterProperty(TextBlock.FontStyleProperty, FontStyles.Italic, out setterCustomCompare));
                    multiDataTriggerCompare.Setters.Add(setterCustomCompare);
                }
                if (sCellSplit[1].Contains("U"))
                {
                    SetCellUnderline(tableView, _ColumnStyle, sCellStyleValue, sCellSplit[0]);
                }
            }

            if (sCellSplit.Length >= 3)
            {
                if (sCellSplit[2] != "") // màu chữ
                {
                    multiDataTrigger.Setters.Add(NewSetterProperty(LightweightCellEditor.ForegroundProperty, new BrushConverter().ConvertFromString(sCellSplit[2]), out setterCustomCompare));
                    multiDataTriggerCompare.Setters.Add(setterCustomCompare);
                }
                if (sCellSplit.Length >= 4)
                {
                    if (sCellSplit[3] != "") // màu nền
                    {
                        multiDataTrigger.Setters.Add(NewSetterProperty(LightweightCellEditor.BackgroundProperty, new BrushConverter().ConvertFromString(sCellSplit[3]), out setterCustomCompare));
                        multiDataTriggerCompare.Setters.Add(setterCustomCompare);
                    }
                }
            }

            MultiDataTriggerCustom multiTriggerExist = _ListMultiTriggerCellCompare.FirstOrDefault(fd => fd.Equals(multiDataTriggerCompare));
            if (multiTriggerExist == null)
            {
                styleCellEditor.Triggers.Add(multiDataTrigger);
                _ListMultiTriggerCellCompare.Add(multiDataTriggerCompare);
            }

        }
        private Condition NewCondition(PropertyPath path, object value, out ConditionCustom conditionCustom)
        {
            conditionCustom = new ConditionCustom(path, value);

            Condition condition = new Condition();
            condition.Binding = new Binding() { Path = path };
            condition.Value = value;
            return condition;
        }


        private void SetStyleRowDefault(Style styleRowControl)
        {
            foreach (Setter setter in _StyleRowDefault.Setters)
            {
                styleRowControl.Setters.Add(new Setter() { Property = setter.Property, Value = setter.Value });
            }
            foreach (var dt in _StyleRowDefault.Triggers)
            {
                if (dt is DataTrigger)
                {
                    DataTrigger dtTrigger = dt as DataTrigger;

                    DataTrigger trigger = new DataTrigger();
                    trigger.Binding = dtTrigger.Binding;
                    trigger.Value = dtTrigger.Value;

                    foreach (Setter setter in dtTrigger.Setters)
                    {
                        trigger.Setters.Add(new Setter() { Property = setter.Property, Value = setter.Value });
                    }
                    styleRowControl.Triggers.Add(trigger);
                }
            }
        }

        private void SetStyleCellDefault(Style styleCellEditor)
        {
            foreach (Setter setter in _StyleCellDefault.Setters)
            {
                styleCellEditor.Setters.Add(new Setter() { Property = setter.Property, Value = setter.Value });
            }
            foreach (var dt in _StyleCellDefault.Triggers)
            {
                if (dt is Trigger)
                {
                    Trigger getTrigger = (Trigger)dt;
                    Trigger newTrigger = new Trigger() { Property = getTrigger.Property, Value = getTrigger.Value };
                    foreach (Setter setter in getTrigger.Setters)
                    {
                        newTrigger.Setters.Add(new Setter() { Property = setter.Property, Value = setter.Value });
                    }
                    styleCellEditor.Triggers.Add(newTrigger);
                }
                else if (dt is DataTrigger)
                {
                    DataTrigger getTrigger = (DataTrigger)dt;
                    DataTrigger newTrigger = new DataTrigger() { Binding = getTrigger.Binding, Value = getTrigger.Value };
                    foreach (Setter setter in getTrigger.Setters)
                    {
                        newTrigger.Setters.Add(new Setter() { Property = setter.Property, Value = setter.Value });
                    }
                    styleCellEditor.Triggers.Add(newTrigger);
                }
                else if (dt is MultiDataTrigger)
                {
                    MultiDataTrigger getMultiDataTrigger = (MultiDataTrigger)dt;
                    MultiDataTrigger newMultiDataTrigger = new MultiDataTrigger();

                    foreach (Condition condition in getMultiDataTrigger.Conditions)
                    {
                        newMultiDataTrigger.Conditions.Add(new Condition() { Binding = condition.Binding, Value = condition.Value });
                    }

                    foreach (Setter setter in getMultiDataTrigger.Setters)
                    {
                        newMultiDataTrigger.Setters.Add(new Setter() { Property = setter.Property, Value = setter.Value });
                    }

                    styleCellEditor.Triggers.Add(newMultiDataTrigger);
                }
            }
        }

        private void SetFormatConditionCollectionDefault(TableView tableView)
        {
            List<FormatCondition> formatTemp = new List<FormatCondition>();
            foreach (FormatCondition formatCondition in _FormatConditionCollectionDefault)
            {
                if (formatCondition.Format != null)
                {
                    if (formatCondition.Format.TextDecorations.Count > 0)
                    {
                        Format newFormat = new Format();
                        TextDecorationCollection newTextDC = new TextDecorationCollection();
                        foreach (TextDecoration textDC in formatCondition.Format.TextDecorations)
                        {
                            TextDecoration newTextDecoration = new TextDecoration();
                            newTextDecoration.Location = textDC.Location;
                            newTextDC.Add(newTextDecoration);
                        }
                        newFormat.TextDecorations = newTextDC;

                        FormatCondition newFormatCondition = new FormatCondition();
                        newFormatCondition.Expression = formatCondition.Expression;
                        newFormatCondition.Format = newFormat;
                        formatTemp.Add(newFormatCondition);
                    }
                }
            }
            tableView.FormatConditions.Clear();
            formatTemp.ForEach(fe => tableView.FormatConditions.Add(fe));
        }

        #endregion



        class DataTriggerCustom
        {

            public DataTriggerCustom(string binding, string value)
            {
                Setters = new List<SetterCustom>();
                Binding = binding;
                Value = value;
            }

            public string Binding { get; set; }
            public string Value { get; set; }
            public List<SetterCustom> Setters { get; set; }


            public bool Equals(DataTriggerCustom dataTriggerCustom)
            {
                if (Binding != dataTriggerCustom.Binding || Value != dataTriggerCustom.Value) return false;

                foreach (SetterCustom setterCustom in Setters)
                {
                    SetterCustom find = dataTriggerCustom.Setters.FirstOrDefault(f =>
                        f.Property == setterCustom.Property &&
                        f.Value == setterCustom.Value);
                    if (find == null) return false;
                }

                return true;
            }
            public DataTrigger GetDataTrigger()
            {
                DataTrigger trigger = new DataTrigger();
                trigger.Binding = new Binding() { Path = new PropertyPath(Binding) };
                trigger.Value = Value;

                foreach (SetterCustom sc in Setters)
                {
                    Setter setter = new Setter();
                    setter.Property = sc.PropertyOriginal;
                    setter.Value = sc.ValueOriginal;
                    trigger.Setters.Add(setter);
                }

                return trigger;
            }
        }

        class SetterCustom
        {
            public SetterCustom(DependencyProperty property, object value)
            {
                PropertyOriginal = property;
                ValueOriginal = value;

                Property = property.ToString();
                Value = value.ToString();
            }

            public string Property { get; set; }
            public string Value { get; set; }

            public DependencyProperty PropertyOriginal { get; set; }
            public object ValueOriginal { get; set; }
        }




        class MultiDataTriggerCustom
        {
            public MultiDataTriggerCustom()
            {
                Conditions = new List<ConditionCustom>();
                Setters = new List<SetterCustom>();
            }

            public List<ConditionCustom> Conditions { get; set; }
            public List<SetterCustom> Setters { get; set; }

            public bool Equals(MultiDataTriggerCustom multiDataTriggerCustom)
            {
                foreach (ConditionCustom conditionCustom in Conditions)
                {
                    ConditionCustom findCondition = multiDataTriggerCustom.Conditions.FirstOrDefault(f =>
                        f.Path == conditionCustom.Path &&
                        f.Value == conditionCustom.Value);
                    if (findCondition == null) return false;
                }

                foreach (SetterCustom setterCustom in Setters)
                {
                    SetterCustom findSetter = multiDataTriggerCustom.Setters.FirstOrDefault(f =>
                        f.Property == setterCustom.Property &&
                        f.Value == setterCustom.Value);
                    if (findSetter == null) return false;
                }
                return true;
            }
            public MultiDataTrigger GetMultiDataTrigger()
            {
                MultiDataTrigger multiDataTrigger = new MultiDataTrigger();
                foreach (ConditionCustom cc in Conditions)
                {
                    Condition condition = new Condition();
                    condition.Binding = new Binding() { Path = cc.PathOriginal };
                    condition.Value = cc.ValueOriginal;
                    multiDataTrigger.Conditions.Add(condition);
                }
                foreach (SetterCustom sc in Setters)
                {
                    Setter setter = new Setter();
                    setter.Property = sc.PropertyOriginal;
                    setter.Value = sc.ValueOriginal;
                    multiDataTrigger.Setters.Add(setter);
                }
                return multiDataTrigger;
            }
        }

        class ConditionCustom
        {
            public ConditionCustom(PropertyPath path, object value)
            {
                PathOriginal = path;
                ValueOriginal = value;

                Path = path.Path;
                Value = value.ToString();
            }

            public string Path { get; set; }
            public string Value { get; set; }

            public PropertyPath PathOriginal { get; set; }
            public object ValueOriginal { get; set; }
        }




        class FormatConditionCustom
        {
            public FormatConditionCustom()
            {
            }

            public string Expression { get; set; }
            public FormatCustom Format { get; set; }
            public string FieldName { get; set; }

            public bool Equals(FormatConditionCustom formatCC)
            {
                if (Expression != formatCC.Expression) return false;
                if (FieldName != formatCC.FieldName) return false;
                if (Format == null && formatCC.Format == null) return true;
                else if (Format != null && formatCC.Format != null)
                {
                    foreach (TextDecorationCustom TextDC in Format.TextDecorations)
                    {
                        TextDecorationCustom findTextDC = formatCC.Format.TextDecorations.FirstOrDefault(f => f.Location == TextDC.Location);
                        if (findTextDC == null) return false;
                    }
                }
                else return false;
                return true;
            }
            public FormatCondition GetFormatCondition()
            {
                if (Format == null) return null;

                Format format = new Format();
                foreach (TextDecorationCustom textDC in Format.TextDecorations)
                {
                    TextDecoration textDecoration = new TextDecoration() { Location = textDC.Location };
                    format.TextDecorations.Add(textDecoration);
                }

                FormatCondition formatCondition = new FormatCondition();
                formatCondition.Expression = Expression;
                formatCondition.Format = format;
                if (FieldName != "") formatCondition.FieldName = FieldName;

                return formatCondition;
            }
        }

        class FormatCustom
        {
            public FormatCustom()
            {
                TextDecorations = new List<TextDecorationCustom>();
            }

            public List<TextDecorationCustom> TextDecorations { get; set; }
        }

        class TextDecorationCustom
        {
            public TextDecorationLocation Location { get; set; }
        }
    }
}


