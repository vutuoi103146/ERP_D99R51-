using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using DevExpress.Xpf.Grid;
using System.Windows;
using Lemon3.Forms;
using Lemon3.Data;
using System.Xml;

namespace Lemon3.Controls.DevExp
{
    public class L3F12
    {
        public string FormID { get; set; }
                 
         public string FILE_PATH { get; set; }
         public string FILE_PATH_RESTORE { get; set; }
                         
        public Dictionary<string ,GridColumn[] > dicColOri=new Dictionary<string ,GridColumn[] >();
                
         public L3F12(string sFormID)
         {
             this.FormID = sFormID;
             SetFILE_PATH();
             SetFILE_PATH_RESTORE();
         }

        /// <summary>
        /// Hiển thị cửa sổ F12 khi click button F12
        /// </summary>
        /// <param name="formName">Tên form hiện tại: DxxFxxxx</param>
        /// <param name="tdbgOwner">Lưới: tdbg</param>
        /// <param name="sOptionalDependencyValue">Tên tùy chọn cho file Restore giao diện lưới</param>
         public void ShowF12(L3GridControl tdbgOwner, string sMode = "0")
        {
            ShowF12(tdbgOwner, false, sMode);
        }

         public void ShowF12(L3GridControl tdbgOwner, bool IsCreateColumn, string sMode)
         {
             D99F6667 frm = new D99F6667();
             frm.L3F12 = this;
             frm.FormID = this.FormID;
             frm.Mode = sMode;
             frm.IsCreateColumn = IsCreateColumn;
             frm.FILE_PATH = this.FILE_PATH;
             frm.FILE_PATH_RESTORE = this.FILE_PATH_RESTORE;
             frm.tdbgOwner = tdbgOwner;

             //So sánh có thay đổi thêm cột desgin so với cột đã chỉnh layout
             if (dicColOri.Count > 0 && dicColOri[sMode].Length > tdbgOwner.Columns.Count)
             {
                 List<string> lsNewCol = new List<string>();

                 lsNewCol = tdbgOwner.Columns.Select(s => s.FieldName).ToList();
                 List<GridColumn> colAddNew = dicColOri[sMode].Where(w => !lsNewCol.Contains(w.FieldName)).Select(s => s).ToList();

                 frm.colAddNew = colAddNew;
             }

             frm.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
             frm.ShowDialog();

         }

#region "Lưu Header vào file xml và đọc: dùng cho lưới load cột động"

         public void AddHeaderToColumns(string filePath, L3GridControl gridControl)
         {
             //Luu thuộc tính Header vào file xml được lưu từ giao diện lưới

             if (string.IsNullOrEmpty(filePath) || gridControl == null)
             {
                 return ;
             }

             // Tải file XML
             XmlDocument xmlDoc = new XmlDocument();
             xmlDoc.Load(filePath);

             // Tìm node Bands trong file XML
             XmlNode bandsNode = xmlDoc.SelectSingleNode("//property[@name='Bands']");

             // Trường hợp có Bands
             if (bandsNode != null && gridControl.Bands != null && gridControl.Bands.Count > 0)
             {
                 foreach (XmlNode bandNode in bandsNode.ChildNodes)
                 {
                     XmlNode headerNode = bandNode.SelectSingleNode("property[@name='Header']");
                     string bandHeader = headerNode != null ? headerNode.InnerText : null;

                     var band = gridControl.Bands.FirstOrDefault(b => b.Header != null && b.Header.ToString() == bandHeader);
                     if (band != null && band.Columns != null)
                     {
                         XmlNode columnsNode = bandNode.SelectSingleNode("property[@name='Columns']");
                         if (columnsNode != null)
                         {
                             foreach (GridColumn column in band.Columns)
                             {
                                 string sDisplayFormat = null;
                                 if (column.EditSettings != null)
                                 {
                                     if (column.EditSettings.GetType() == typeof(L3SpinEditSettings))
                                     {
                                         var spinSettings = (L3SpinEditSettings)column.EditSettings; 
                                         if (spinSettings.Mask != null && spinSettings.Mask != "") sDisplayFormat = spinSettings.Mask;
                                     }                                     
                                 }
                                 
                                 AddHeaderToColumn(xmlDoc, columnsNode, gridControl, column, sDisplayFormat); 
                             }
                         }
                     }
                 }
             }
             else // Trường hợp không có Bands
             {
                 XmlNode columnsNode = xmlDoc.SelectSingleNode("//property[@name='Columns']");
                 if (columnsNode != null)
                 {
                     foreach (GridColumn column in gridControl.Columns)
                     {
                         string sDisplayFormat = null;
                         if (column.EditSettings != null)
                         {
                            if (column.EditSettings.GetType() == typeof(L3SpinEditSettings))
                            {
                                var spinSettings = (L3SpinEditSettings)column.EditSettings; 
                                if (spinSettings.Mask != null && spinSettings.Mask != "") sDisplayFormat = spinSettings.Mask;                                                          
                            }
                         }

                         AddHeaderToColumn(xmlDoc, columnsNode, gridControl, column, sDisplayFormat); 
                     }
                 }
             }

             // Lưu lại file XML sau khi thêm Header
             xmlDoc.Save(filePath);
            
         }

         private void AddHeaderToColumn(XmlDocument xmlDoc, XmlNode columnsNode, L3GridControl gridControl, GridColumn column, string sDisplayFormat)
         {
             // Hàm thêm hoặc cập nhật Header cho từng cột 
             foreach (XmlNode columnNode in columnsNode.ChildNodes)
             {
                 XmlNode fieldNameNode = columnNode.SelectSingleNode("property[@name='FieldName']");
                 XmlNode headerNode = columnNode.SelectSingleNode("property[@name='Header']");

                 if (fieldNameNode != null && fieldNameNode.InnerText == column.FieldName)
                 {
                     if (headerNode == null)
                     {
                         headerNode = xmlDoc.CreateElement("property");
                         ((XmlElement)headerNode).SetAttribute("name", "Header");
                         columnNode.AppendChild(headerNode);
                     }

                     headerNode.InnerText = column.Header != null ? column.Header.ToString() : string.Empty;
                     
                     if (sDisplayFormat != null)
                     {
                         var editSettingsType = column.EditSettings.GetType();
                         
                         if (editSettingsType == typeof(L3SpinEditSettings))
                         {
                             XmlNode displayFormat = columnNode.SelectSingleNode("property[@name='DisplayFormat']");
                             if (displayFormat == null)
                             {
                                 displayFormat = xmlDoc.CreateElement("property");
                                 ((XmlElement)displayFormat).SetAttribute("name", "DisplayFormat");
                                 displayFormat.InnerText = sDisplayFormat;
                                 columnNode.AppendChild(displayFormat);
                             }
                        }
                     }
                                 
                     break;
                 }
             }
                         
         }


         public void RestoreGridLayoutWithHeaders(string filePath, L3GridControl gridControl)
         {
             //Đọc giá trị của thuộc tính Header từ file xml gán lên Header của cột

             if (string.IsNullOrEmpty(filePath) || gridControl == null)
             {
                 return;
             }

             // Tải file XML để đọc thông tin Header
             XmlDocument xmlDoc = new XmlDocument();
             xmlDoc.Load(filePath);

             // Tìm node Bands trong file XML
             XmlNode bandsNode = xmlDoc.SelectSingleNode("//property[@name='Bands']");

             // Trường hợp có Bands
             if (bandsNode != null && gridControl.Bands != null && gridControl.Bands.Count > 0)
             {
                 foreach (XmlNode bandNode in bandsNode.ChildNodes)
                 {
                     XmlNode headerNode = bandNode.SelectSingleNode("property[@name='Header']");
                     string bandHeader = headerNode != null ? headerNode.InnerText : null;

                     var band = gridControl.Bands.FirstOrDefault(b => b.Header != null && b.Header.ToString() == bandHeader);
                     if (band != null && band.Columns != null)
                     {
                         XmlNode columnsNode = bandNode.SelectSingleNode("property[@name='Columns']");
                         if (columnsNode != null)
                         {
                             foreach (GridColumn column in band.Columns)
                             {
                                 RestoreColumnHeaderFromXml(columnsNode, gridControl, column);
                             }
                         }
                     }
                 }
             }
             else // Trường hợp không có Bands
             {
                 XmlNode columnsNode = xmlDoc.SelectSingleNode("//property[@name='Columns']");
                 if (columnsNode != null)
                 {
                     foreach (GridColumn column in gridControl.Columns)
                     {
                         RestoreColumnHeaderFromXml(columnsNode, gridControl, column);
                     }
                 }
             }
         }

         private void RestoreColumnHeaderFromXml(XmlNode columnsNode, L3GridControl gridControl, GridColumn column)
         {
             //Hàm khôi phục Header của cột từ node Columns

             if (columnsNode == null || column == null)
             {
                 return; // Không làm gì nếu tham số null
             }

             foreach (XmlNode columnNode in columnsNode.ChildNodes)
             {
                 XmlNode fieldNameNode = columnNode.SelectSingleNode("property[@name='FieldName']");
                 XmlNode headerNode = columnNode.SelectSingleNode("property[@name='Header']");
                 XmlNode displayFormat = columnNode.SelectSingleNode("property[@name='DisplayFormat']");

                 if (fieldNameNode != null && fieldNameNode.InnerText == column.FieldName)
                 {
                     if (headerNode != null)
                        column.Header = headerNode.InnerText; // Gán Header cho cột

                     if (displayFormat != null )
                     {
                         ////if (column.EditSettings == null)
                         ////{
                             if (displayFormat.InnerText.ToUpper().StartsWith("N"))
                                 gridControl.InputNumber288(displayFormat.InnerText.ToString(), false, false, column);
                             else if (displayFormat.InnerText.ToUpper().StartsWith("P"))
                                 gridControl.InputPercent(displayFormat.InnerText.ToString(), false, false, 28, 8, column);
                         ////}
                         
                     }

                     break;
                 }
             }
         }

#endregion
        
        /// <summary>
        /// Sao lưu giao diện lưới mặc định ban đầu (khi người dùng chưa tác động)
        /// </summary>
        /// <param name="formName">Tên form hiện tại: DxxFxxxx</param>
        /// <param name="tdbgBackup">Lưới backup: tdbg</param>
        /// <param name="sMode">Tùy chọn cho file lưu giao diện lưới để Restore</param>
        /// <param name="IsCreateColumn">IsCreateColumn: false (cột được tạo cố định từ lưới đã có), true (lưới và cột được tạo động) </param>
         public void BackupLayoutGridOriginal(L3GridControl tdbgBackup, string sMode = "0")
        {  
            BackupLayoutGridOriginal( tdbgBackup, false, sMode);
        }

         public void BackupLayoutGridOriginal(L3GridControl tdbgBackup, bool IsCreateColumn, string sMode)
         {
             //Lưu lại tất cả các cột gốc của lưới design
             if (dicColOri.Count > 0)
             {
                 if (dicColOri.ContainsKey(sMode)) dicColOri.Remove(sMode);
             }
             dicColOri.Add(sMode, tdbgBackup.Columns.ToArray());     

             tdbgBackup.SaveLayoutToXml(FILE_PATH_RESTORE);

             ////if (IsCreateColumn == true) AddHeaderToColumns(FILE_PATH_RESTORE, tdbgBackup);
             AddHeaderToColumns(FILE_PATH_RESTORE, tdbgBackup);
            
             SaveF12(this.FormID, "XmlContent", FILE_PATH_RESTORE, sMode);
             File.Delete(FILE_PATH_RESTORE);
         }
                       
        /// <summary>
        /// Khôi phục giao diện lưới mặc định ban đầu (khi người dùng chưa tác động)
        /// </summary>
        /// <param name="tdbgRestore"></param>
        /// <param name="sMode">Tùy chọn cho file Restore giao diện lưới</param>
         /// <param name="IsCreateColumn">IsCreateColumn: false (cột được tạo cố định từ lưới đã có), true (lưới và cột được tạo động) </param>
        public void RestoreLayoutFromXml(L3GridControl tdbgRestore, string sMode = "0")
         {
             RestoreLayoutFromXml(tdbgRestore, false, sMode);
         }

        public void RestoreLayoutFromXml(L3GridControl tdbgRestore, bool IsCreateColumn, string sMode)
        {
            string sField = "";
            string sFieldNew = "";

            sField = "XmlContent";
            sFieldNew = "XmlContentNew";

            if (File.Exists(ReturnFileXML(FormID, sFieldNew, FILE_PATH, sMode)))
            {
                if (IsCreateColumn == true)
                {
                    if (tdbgRestore.Bands.Count > 0) tdbgRestore.Bands.Clear();
                    if (tdbgRestore.Columns.Count > 0) tdbgRestore.Columns.Clear();
                }

                tdbgRestore.RestoreLayoutFromXml(FILE_PATH);
                HorizontalHeaderContentAlignment(tdbgRestore);

                ////if (IsCreateColumn == true) RestoreGridLayoutWithHeaders(FILE_PATH, tdbgRestore);//Dùng cho lưới tạo cột động
                RestoreGridLayoutWithHeaders(FILE_PATH, tdbgRestore);

                File.Delete(FILE_PATH);

            }
            else if (File.Exists(ReturnFileXML(FormID, sField, FILE_PATH_RESTORE, sMode)))
            {
                if (IsCreateColumn == true)
                {
                    if (tdbgRestore.Bands.Count > 0) tdbgRestore.Bands.Clear();
                    if (tdbgRestore.Columns.Count > 0) tdbgRestore.Columns.Clear();
                }

                tdbgRestore.RestoreLayoutFromXml(FILE_PATH_RESTORE);
                HorizontalHeaderContentAlignment(tdbgRestore);

                //if (IsCreateColumn == true) RestoreGridLayoutWithHeaders(FILE_PATH_RESTORE, tdbgRestore);//Dùng cho lưới tạo cột động
                RestoreGridLayoutWithHeaders(FILE_PATH_RESTORE, tdbgRestore);

                File.Delete(FILE_PATH_RESTORE);

            }
        }

        public void HorizontalHeaderContentAlignment(L3GridControl tdbgGrid)
        {
            foreach (GridColumn col in tdbgGrid.Columns)
            {
                col.HorizontalHeaderContentAlignment = HorizontalAlignment.Center;
            }
            BandHorizontalHeaderContentAlignment(tdbgGrid.Bands);
        }
        public void BandHorizontalHeaderContentAlignment(IList<GridControlBand> bandCollection)
        {
            foreach (GridControlBand band in bandCollection)
            {
                band.HorizontalHeaderContentAlignment = HorizontalAlignment.Center;
                BandHorizontalHeaderContentAlignment(band.Bands);
            }
        }

        public void SetFILE_PATH()
        {
            FILE_PATH = String.Format("{0}_{1}.xml", FormID, L3.UserID);
        }


        public void SetFILE_PATH_RESTORE()
        {
            FILE_PATH_RESTORE = String.Format("{0}_Original_{1}.xml", FormID, L3.UserID);
        }

        public string ReturnFileXML(string sFormID, string sFieldXML = "", string sFile = "", string sMode = "0")
        {
            string sSQL = "";

            sSQL = "Select * From D91T6668 WITH(NOLOCK) " + Environment.NewLine;
            sSQL += "Where FormID = " + L3SQLClient.SQLString(sFormID) + " And UserID = " + L3SQLClient.SQLString(L3.UserID) + Environment.NewLine;
            sSQL += " And ModuleID = " + L3SQLClient.SQLString(sFormID.Substring(1, 2)) + " And Mode = " + L3SQLClient.SQLString(sMode) + Environment.NewLine;
            if (sFieldXML != "") sSQL += " And " + sFieldXML + " is not null ";

            DataTable dt = L3SQLServer.ReturnDataTable(sSQL);
            if (dt.Rows.Count > 0)
            {
                string sXMLContent = dt.Rows[0][sFieldXML].ToString();
                File.WriteAllText(sFile, sXMLContent);
            }
            else
                return "";

            return sFile;
        }

        public  bool CheckSaveF12(string sFormID, string sFieldXML = "", string sMode = "0")
        {
            string sSQL = "";

            sSQL = "Select * From D91T6668 WITH(NOLOCK) " + Environment.NewLine;
            sSQL += "Where FormID = " + L3SQLClient.SQLString(sFormID) + " And UserID = " + L3SQLClient.SQLString(L3.UserID) + Environment.NewLine;
            sSQL += " And ModuleID = " + L3SQLClient.SQLString(sFormID.Substring(1, 2)) + " And Mode = " + L3SQLClient.SQLString(sMode) + Environment.NewLine;
            if (sFieldXML != "") sSQL += " And " + sFieldXML + " is not null ";

            return L3SQLServer.ExistRecord(sSQL);
        }

        public  void SaveF12(string sFormID, string sFieldXML, string sFileXML, string sMode = "0")
        {
            string sSQL;

            string sFileContent = System.IO.File.ReadAllText(sFileXML);

            if (CheckSaveF12(sFormID, "", sMode) == true)
            {
                sSQL = SQLUpdateD91T6668(sFormID, sFieldXML, sMode).ToString();
            }
            else
            {
                sSQL = SQLInsertD91T6668(sFormID, sFieldXML, sMode).ToString();
            }


            System.Data.SqlClient.SqlConnection conn = null;
            System.Data.SqlClient.SqlTransaction trans = null;
            try
            {
                conn = new System.Data.SqlClient.SqlConnection(L3.ConnectionString);
                conn.Open();
                trans = conn.BeginTransaction();

                L3SQLServer.ExecuteNoneQuery(sSQL, CommandType.Text, new string[] { "@" + sFieldXML }, new object[] { sFileContent }, conn, trans);

                trans.Commit();
                conn.Close();
                conn.Dispose();

            }
            catch (Exception ex)
            {
                try
                {
                    trans.Rollback();
                    conn.Close();
                }
                catch (Exception ex1)
                {

                }

            }


        }







        #region "SQL function"
        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLInsertD91T6668
        // # Created User: 
        // # Created Date: 14/04/2022 11:16:05
        // #---------------------------------------------------------------------------------------------------
        public  StringBuilder SQLInsertD91T6668(string sFormID, string sFieldXml, string sMode = "0")
        {
            StringBuilder sSQL = new StringBuilder();
            sSQL.Append("-- Luu XML " + Environment.NewLine);
            sSQL.Append("Insert Into D91T6668(");
            sSQL.Append("ModuleID, FormID, UserID, Mode, " + Environment.NewLine);
            sSQL.Append(sFieldXml);
            sSQL.Append(") Values(" + Environment.NewLine);
            sSQL.Append(L3SQLClient.SQLString(sFormID.Substring(1, 2)) + L3.COMMA);  // ModuleID, varchar[5], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(sFormID) + L3.COMMA);  // FormID, varchar[20], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(L3.UserID) + L3.COMMA);  // UserID, varchar[50], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(sMode) + L3.COMMA + Environment.NewLine);  // Mode, varchar[50], NOT NULL
            sSQL.Append("@" + sFieldXml + Environment.NewLine);  // XmlContent, xml, NOT NULL
            sSQL.Append(") ");
            return sSQL;
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLUpdateD91T6668
        // # Created User: 
        // # Created Date: 14/04/2022 11:21:59
        // #---------------------------------------------------------------------------------------------------
        public  StringBuilder SQLUpdateD91T6668(string sFormID, string sFieldXml, string sMode = "0")
        {
            StringBuilder sSQL = new StringBuilder();
            sSQL.Append("-- Cap nhat XML " + Environment.NewLine);
            sSQL.Append("Update D91T6668 Set ");
            sSQL.Append(sFieldXml + " = @" + sFieldXml + Environment.NewLine);  // xml, NOT NULL
            sSQL.Append(" Where UserID = " + L3SQLClient.SQLString(L3.UserID) + " And FormID = " + L3SQLClient.SQLString(sFormID));
            sSQL.Append(" And ModuleID = " + L3SQLClient.SQLString(sFormID.Substring(1, 2)) + " And Mode = " + L3SQLClient.SQLString(sMode));
            return sSQL;
        }
        #endregion

    }
}
