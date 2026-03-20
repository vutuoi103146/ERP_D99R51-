using DevExpress.Data;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid;
using Lemon3;
using Lemon3.Controls.DevExp;
using Lemon3.Data;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Lemon3.Controls.DevExp
{
    public class L3CreateColumnsForGridControl
    {

        #region Grid Control
        private bool bUseControlFormat = false;
        private bool bUseStyleCaption = false;

        private bool bUseExpression = false;
        private bool bUseControlType = false;
 private bool bUseGroupIndex = false;
        public void CreateColumns(L3GridControl tdbg, DataTable bandColumn)
        {
            if (bandColumn == null) return;
            if (bandColumn.Rows.Count == 0) return;
            bUseControlFormat = bandColumn.Columns.Contains("ControlFormat");
            bUseStyleCaption = bandColumn.Columns.Contains("StyleCaption");
            bUseExpression = bandColumn.Columns.Contains("Expression");
            bUseControlType = bandColumn.Columns.Contains("ControlType");
            bUseGroupIndex = bandColumn.Columns.Contains("GroupIndex");
            // Parent Node
            var parentNotes = GetBandNote(bandColumn, null, 0);

            // Kiểm tra có tồn tại band
            var checkExistBand = bandColumn.AsEnumerable().FirstOrDefault(fd => fd.Field<byte>("Level") > 0);

            if (checkExistBand != null) // Tạo band
            {
                foreach (var paNo in parentNotes)
                {
                    // Band level 0
                    GridControlBand band = CreateBand(paNo);
                    var checkExistChild = CheckExistChild(bandColumn, paNo.captionID, 1);

                    if (checkExistChild == null) // Tạo column
                    {
                        band.OverlayHeaderByChildren = true;
                        tdbg.IsUseOverlayHeaderByChildren = true;
                        CreateGridColumn(tdbg, paNo, band);
                    }
                    if (L3ConvertType.L3String(band.Header) == "")
                    {
                       band.OverlayHeaderByChildren = true;
                       tdbg.IsUseOverlayHeaderByChildren = true;
                    }
                     
                    tdbg.Bands.Add(band);

                    LoadBandLevelChild(tdbg, bandColumn, paNo.captionID, band, 1);// Tạo level 1
                }
            }
            else // Ngược lại tạo column
            {
                foreach (var paNo in parentNotes)
                {
                    CreateGridColumn(tdbg, paNo, null);
                }
            }

        }

        private void LoadBandLevelChild(
            L3GridControl tdbg,
            DataTable bandColumn,
            string captionID,
            GridControlBand bandParent,
            int iLevel)
        {
            var levels = GetBandNote(bandColumn, captionID, iLevel);

            if (levels.Count() != 0)
            {
                foreach (var lv in levels)
                {
                    var checkExistChild = CheckExistChild(bandColumn, lv.captionID, iLevel + 1);

                    if (checkExistChild != null) // Nếu tồn tại child thì tạo band
                    {
                        GridControlBand band = CreateBand(lv);
                        bandParent.Bands.Add(band);

                        if (L3ConvertType.L3String(lv.captionName) == "")
                            band.OverlayHeaderByChildren = true;

                        LoadBandLevelChild(tdbg, bandColumn, lv.captionID, band, iLevel + 1); // Tạo cấp 2
                    }
                    else // Ngược lại tạo column
                    {
                        CreateGridColumn(tdbg, lv, bandParent);
                    }
                }
            }
        }

        //private void LoadBandLevelChild(
        //    L3GridControl tdbg,
        //    DataTable bandColumn,
        //    string captionID,
        //    GridControlBand bandParent,
        //    int iLevel)
        //{
        //    var level2 = GetBandNote(bandColumn, captionID, iLevel);

        //    if (level2.Count() != 0)
        //        foreach (var lv2 in level2)
        //        {
        //            var checkExistChild = CheckExistChild(bandColumn, lv2.captionID, iLevel + 1);

        //            if (checkExistChild != null) // Nếu tồn tại child thì tạo band
        //            {
        //                GridControlBand band = CreateBand(lv2);
        //                bandParent.Bands.Add(band);

        //                if (L3ConvertType.L3String(lv2.captionName) == "")
        //                    band.OverlayHeaderByChildren = true;

        //                LoadBandLevelChild(tdbg, bandColumn, lv2.captionID, band, iLevel + 1); // Tạo cấp 2
        //            }
        //            else // Ngược lại tạo column
        //            {
        //                CreateGridColumn(tdbg, lv2, bandParent);
        //            }
        //        }
        //}

        private DataRow CheckExistChild(
            DataTable bandColumn,
            string captionID,
            int level)
        {
            return bandColumn.AsEnumerable()
                        .FirstOrDefault(fd =>
                            fd.Field<string>("ParentNodeID") == captionID
                            && fd.Field<byte>("Level") == level
                            );
        }

        private EnumerableRowCollection<FieldInfoGet> GetBandNote(
            DataTable bandColumn,
            string captionID,
            int level)
        {

            if (String.IsNullOrEmpty(captionID))
            {
                return bandColumn.AsEnumerable()
                    .Where(w => w.Field<byte>("Level") == level)
                    .Select(s =>
                        new FieldInfoGet()
                        {
                            captionID = s.Field<string>("CaptionID"),
                            captionName = s.Field<string>("CaptionName"),
                            fieldName = s.Field<string>("FieldName"),
                            dataType = s.Field<string>("DataType"),
                            length = L3ConvertType.L3Int(s.Field<object>("Length")),
                            dataFormat = s.Field<string>("DataFormat"),
                            sumFooter = s.Field<string>("SumFooter"),
                            isHide = L3ConvertType.L3Bool(s.Field<object>("IsHide")),
                            controlFormat = GetControlFormat(s),
                            styleCaption = GetStyleCaption(s),
                            expression = GetExpression(s),
                            controlType = GetControlType(s),
                            groupIndex = GetGroupIndex(s),
                            fix = LocationColumnFixed(s)
                        }
                    );
            }
            else
            {
                return bandColumn.AsEnumerable()
                    .Where(w =>
                        w.Field<string>("ParentNodeID") == captionID
                        && w.Field<byte>("Level") == level
                        )
                    .Select(s =>
                      new FieldInfoGet()
                        {
                            captionID = s.Field<string>("CaptionID"),
                            captionName = s.Field<string>("CaptionName"),
                            fieldName = s.Field<string>("FieldName"),
                            dataType = s.Field<string>("DataType"),
                            length = L3ConvertType.L3Int(s.Field<object>("Length")),
                            dataFormat = s.Field<string>("DataFormat"),
                            sumFooter = s.Field<string>("SumFooter"),
                            isHide = L3ConvertType.L3Bool(s.Field<object>("IsHide")),
                            controlFormat = GetControlFormat(s),
                            styleCaption = GetStyleCaption(s),
                            expression = GetExpression(s),
                            controlType = GetControlType(s),
                            groupIndex = GetGroupIndex(s),
                            fix = LocationColumnFixed(s)
                        }
                    );
            }
        }

        private string GetControlFormat(DataRow s)
        {
            if (bUseControlFormat) return s.Field<string>("ControlFormat");
            return "";
        }

        private string GetStyleCaption(DataRow s)
        {
            if (bUseStyleCaption) return s.Field<string>("StyleCaption");
            return "";
        }

        private string GetExpression(DataRow s)
        {
            if (bUseExpression) return s.Field<string>("Expression");
            return "";
        }
        private string GetControlType(DataRow s)
        {
            if (bUseControlType) return s.Field<string>("ControlType");
            return "";
        }

        private string GetGroupIndex(DataRow s)
        {
            if (bUseGroupIndex) return s.Field<string>("GroupIndex");
            return "";
        }


        /// giá trị ra từ database fix cột Left hoặc Right hoặc không
        private string LocationColumnFixed(DataRow s)
        {
            try
            {
                return s.Field<string>("Fix");
            }
            catch { return ""; }
        }


        private GridControlBand CreateBand(FieldInfoGet info)
        {
            GridControlBand band = new GridControlBand();
            band.Header = info.captionName;
            band.HorizontalHeaderContentAlignment = System.Windows.HorizontalAlignment.Center;
            if (info.fix == "L") band.Fixed = FixedStyle.Left;
            else if (info.fix == "R") band.Fixed = FixedStyle.Right;
            return band;
        }
        private string GetColumnName(string fieldName)
        {
            //string strFind = @":;\{},()""<>=&~+-*/";
            try
            {
                return "COL_" + System.Text.RegularExpressions.Regex.Replace(fieldName, "[^a-zA-Z0-9_]+", "_", System.Text.RegularExpressions.RegexOptions.Compiled);
            }
            catch (Exception)
            {
                return "COL_" + fieldName;
            }
        }
        private void SetStyleCaption(GridColumn column, FieldInfoGet noteInfo)
        {
            if (noteInfo.styleCaption == "") return;
            if (noteInfo.styleCaption == null) return;
            Style sHeaderStyle = new System.Windows.Style();
            string sCell = noteInfo.styleCaption.Replace(" ", "").Replace("(", "").Replace(")", "");
            string[] sCellSplit = sCell.Split(',');
            if (sCellSplit[0].Contains("B"))
            {
                sHeaderStyle.Setters.Add(new Setter(ContentControl.FontWeightProperty, FontWeights.Bold));
            }
            if (sCellSplit[0].Contains("I"))
            {
                sHeaderStyle.Setters.Add(new Setter(ContentControl.FontStyleProperty, FontStyles.Italic));
            }
            if (sCellSplit[0].Contains("U"))
            {
                //sHeaderStyle.Setters.Add(new Setter(ContentControl.FontStyleProperty, FontStyles.u));
            }

            if (sCellSplit.Length >= 2)
            {
                if (sCellSplit[1] != "") // màu chữ
                {
                    sHeaderStyle.Setters.Add(new Setter(ContentControl.ForegroundProperty, new System.Windows.Media.BrushConverter().ConvertFromString(sCellSplit[1])));
                }
                if (sCellSplit.Length >= 3)
                {
                    if (sCellSplit[2] != "") // màu nền
                    {
                        sHeaderStyle.Setters.Add(new Setter(ContentControl.BackgroundProperty, new System.Windows.Media.BrushConverter().ConvertFromString(sCellSplit[2])));
                    }
                }
            }
            column.HeaderStyle = sHeaderStyle;
        }

        private static DataTemplate GetDataImageTemplate()
        {
            DataTemplate template = new DataTemplate();
            FrameworkElementFactory factory = new FrameworkElementFactory(typeof(ImageEdit));
            factory.SetValue(ImageEdit.MaxHeightProperty,(double) 50);
            //factory.SetBinding(TextBlock.TextProperty, new Binding(string.Format("[{0}]", count)));
            template.VisualTree = factory;

            return template;
        }

        private DataTemplate CreateDataTemplateHyperLink()
        {
            string myCellTemplate = "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
            "xmlns:dxe=\"http://schemas.devexpress.com/winfx/2008/xaml/editors\">" +
            "<dxe:HyperlinkEdit Name=\"PART_Editor\"  AllowAutoNavigate=\"True\" HorizontalContentAlignment=\"Center\" " +
            "Text=\"{Binding RowData.Row.Value}\"/></DataTemplate>";
            DataTemplate dataTemplate = System.Windows.Markup.XamlReader.Load(GetStreamFromString(myCellTemplate)) as DataTemplate;
            return dataTemplate;
        }

        public static System.IO.Stream GetStreamFromString(string s)
        {
            var stream = new System.IO.MemoryStream();
            var writer = new System.IO.StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
        private void CreateGridColumn(
            L3GridControl tdbg,
            FieldInfoGet noteInfo,
            GridControlBand band
            )
        {
            GridColumn column = new GridColumn();
            column.Name = GetColumnName(noteInfo.fieldName);
            column.FieldName = noteInfo.fieldName;
            column.Header = noteInfo.captionName;
            column.HorizontalHeaderContentAlignment = System.Windows.HorizontalAlignment.Center;
            SetStyleCaption(column, noteInfo);
            if (bUseControlFormat && noteInfo.controlFormat != null)
            {
                string[] arrFormat = noteInfo.controlFormat.Split(';');
                if (arrFormat.Contains("R"))
                    tdbg.LockCoumns(true, column);
                if (arrFormat.Contains("M"))
                {
                    column.AllowCellMerge = true;
                    tdbg.SelectionMode = MultiSelectMode.None;
                }
           
            }
            column.Width = noteInfo.length;
            column.Visible = !noteInfo.isHide;
            column.ShowInColumnChooser = !noteInfo.isHide;
            column.FixedWidth = true;
            column.IsSmart = true;
            
            if (noteInfo.controlType != null &&  noteInfo.controlType.ToLower() =="i")
            {
                ImageEditSettings imageEdit = new ImageEditSettings();
                column.EditSettings = imageEdit;
            }
            if (noteInfo.groupIndex != null && noteInfo.groupIndex.Trim() != "")
            {
                column.GroupIndex = L3ConvertType.L3Int(noteInfo.groupIndex.Trim());
            }

            if (noteInfo.fix == "L") column.Fixed = FixedStyle.Left;
            else if (noteInfo.fix == "R") column.Fixed = FixedStyle.Right;


            if (!String.IsNullOrEmpty(noteInfo.dataType))
            {
                switch (noteInfo.dataType.ToUpper())
                {
                    case "S":
                        TextEditSettings txtES = new TextEditSettings();
                        txtES.TextWrapping = System.Windows.TextWrapping.Wrap;
                        txtES.AcceptsReturn = true;
                        column.EditSettings = txtES;
                        break;
                    case "L":
                        column.CellTemplate = CreateDataTemplateHyperLink();
                        break;
                    case "N":
                        if (!String.IsNullOrEmpty(L3ConvertType.L3String(noteInfo.dataFormat)))
                        {
                            if (noteInfo.dataFormat.ToLower().StartsWith("P"))
                            {
                                tdbg.InputPercent(noteInfo.dataFormat, false, false, 28, 8, column);
                            }
                            else
                            {
                                tdbg.InputNumber288(L3ConvertType.L3String(noteInfo.dataFormat), false, false, column);
                            }
                        }
                        break;

                    case "D":
                        if (L3ConvertType.L3String(noteInfo.dataFormat) != "")
                            tdbg.InputDate(noteInfo.dataFormat, column);
                        else
                            tdbg.InputDate(column);
                        break;

                    case "C":
                        column.UnboundType = UnboundColumnType.Boolean;
                        column.EditSettings = new CheckEditSettings();
                        break;
                }

            }
            if (!String.IsNullOrEmpty(noteInfo.expression))
            {
                //column.FieldName = "";
                column.UnboundExpression = noteInfo.expression;
                column.UnboundType = UnboundColumnType.Decimal;
            }
            if (!String.IsNullOrEmpty(L3ConvertType.L3String(noteInfo.sumFooter)))
                if (noteInfo.sumFooter == "1")
                {

                    tdbg.FooterText(
                          new GridColumn[] { },
                          new GridColumn[] { column },
                          true
                          );
                }
                else if (noteInfo.sumFooter == "2") //COUNT
                {

                    tdbg.FooterText(
                          new GridColumn[] { column },
                          new GridColumn[] {  },
                          true
                          );
                }
                else if (noteInfo.sumFooter == "" || noteInfo.sumFooter == "0")
                {

                }
                else
                {
                    tdbg.FooterTextSum(column, true, noteInfo.sumFooter);
                }
            if (band != null)
                band.Columns.Add(column);
            else
                tdbg.Columns.Add(column);
        }


        /// <summary>
        /// Xóa toàn bộ band và column
        /// </summary>
        public void TDBGridRemoveAllBandAndColumn(L3GridControl tdbg)
        {
            tdbg.IsUseOverlayHeaderByChildren = false;
            tdbg.Bands.Clear();
            tdbg.Columns.Clear();
        }


        /// <summary>
        /// Lọc band parent hoặc column
        /// </summary>
        public void TDBGridFilterBandOrColumn(
            L3GridControl tdbg, string bandOrColumnFilter = "")
        {
            #region Lọc band
            if (!String.IsNullOrEmpty(bandOrColumnFilter))
            {
                // Lọc band
                if (tdbg.Bands != null && tdbg.Bands.Count != 0)
                {
                    var bandExist = tdbg.Bands.Where(w => w.Header.ToString().Contains(bandOrColumnFilter)).Select(s => s);

                    if (bandExist != null)
                    {
                        List<GridControlBand> bandRemove = new List<GridControlBand>();
                        foreach (var band in tdbg.Bands)
                        {
                            if (!bandExist.Contains(band))
                            {
                                bandRemove.Add(band);
                            }
                        }

                        foreach (var band in bandRemove)
                        {
                            tdbg.Bands.Remove(band);
                        }
                    }
                }
                // Lọc column
                else if (tdbg.Columns != null && tdbg.Columns.Count != 0)
                {
                    var bandExist = tdbg.Columns.Where(w => w.Header.ToString().Contains(bandOrColumnFilter)).Select(s => s);

                    if (bandExist != null)
                    {
                        List<GridColumn> columnRemove = new List<GridColumn>();
                        foreach (var column in tdbg.Columns)
                        {
                            if (!bandExist.Contains(column))
                            {
                                columnRemove.Add(column);
                            }
                        }

                        foreach (var band in columnRemove)
                        {
                            tdbg.Columns.Remove(band);
                        }
                    }
                }

            }
            #endregion
        }
        #endregion



        class FieldInfoGet
        {
            public string captionID { get; set; }
            public string captionName { get; set; }
            public string fieldName { get; set; }
            public string dataType { get; set; }
            public int length { get; set; }
            public string dataFormat { get; set; }
            public string sumFooter { get; set; }
            public bool isHide { get; set; }
            public string fix { get; set; }
            public string controlFormat { get; set; }

            public string styleCaption { get; set; }

            public string expression { get; set; }
            public string controlType { get; set; }
            public string groupIndex { get; set; }
        }
    }
}
