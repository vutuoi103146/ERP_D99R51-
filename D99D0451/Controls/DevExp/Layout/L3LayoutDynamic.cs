using DevExpress.Xpf.Core;
using Lemon3.Forms;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml;

namespace Lemon3.Controls.DevExp.Layout
{
    public class L3LayoutDynamic
    {
        public static string LogFile = "Lemon3LayoutDynamic.log";
        public string ModuleID { get; set; }
        public string FormID { get; set; }

        public string FormTypeID { get; set; }
        public L3UserControl UserControlContent { get; set; }
        public L3Page PageLemon3 { get; set; }
        public string LAYOUT_SUPPORT = "";

        public string ShowAllLayout()
        {
            D91F6666 f66 = new D91F6666();
            f66.L3LayoutDynamic = this;
            f66.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            f66.ShowDialog();
            if (f66.FormID == "") return "";
            if (f66.FormID == this.FormID) return "";
            return f66.FormID;
        }
        public static bool SetContentForFrame(Frame frm, L3UserControl ctr)
        {
            try
            {
                Page pape = new Page();
                pape.ShowsNavigationUI = false;
                frm.NavigationUIVisibility = System.Windows.Navigation.NavigationUIVisibility.Hidden;
                ThemeManager.SetTheme(pape, L3WpfConst.L3Theme);
                pape.Content = ctr;
                frm.Navigate(pape);
                frm.Style = Lemon3.Styles.L3Styles.StyleWindows();
                return true;
            }
            catch (Exception ex)
            {
                string strEr = "Error Load UserControl to Frame: " + ex.Message;
                WriteLogFile(strEr);
                Lemon3.Messages.L3Msg.MyMsg(strEr);
                return false;
            }

        }
        public static void WriteLogFile(String Text)
        {
            Lemon3.IO.L3LogFile.WriteLogFile(Text, LogFile);
        }
        private void DeleteFileLayout(string sPathFile)
        {
            try
            {
                if (File.Exists(sPathFile))
                {
                    File.Delete(sPathFile);
                }
            }
            catch (Exception ex)
            {
                Lemon3.IO.L3LogFile.WriteLogFile("Error delete File: " + ex.Message, LogFile);
            }
        }
        public Object GetContentControl(String sFormID, bool bUpdateFormID)
        {
            if (sFormID == "") return null;
            String _ContentXAML = "";

            try
            {
                DataTable dtTemp = Lemon3.Data.L3SQLServer.ReturnDataTable(SQLStoreD91P6666(0, sFormID));
                if (dtTemp == null || dtTemp.Rows.Count == 0) throw new Exception("File XAML not exits orelse Emtry");
                _ContentXAML = L3DataTable.GetValue(dtTemp, "XAMLContent");
                if (bUpdateFormID) FormID = L3DataTable.GetValue(dtTemp, "FormID");
                if (_ContentXAML == "") throw new Exception("File XAML not exits orelse Emtry");
                _ContentXAML = Lemon3.Encryption.AES.Decrypt(_ContentXAML);
                String path = L3.ApplicationSetup + @"\" + "Layout.xaml";
                File.WriteAllBytes(path, Convert.FromBase64String(_ContentXAML));
                XmlReader xmlContent = XmlReader.Create(path);
                Object ctrl = System.Windows.Markup.XamlReader.Load(xmlContent);
                xmlContent.Close();
                DeleteFileLayout(path);
                return ctrl;
            }
            catch (Exception ex)
            {
                string strEr = "Error Load UserControl Content: " + ex.Message;
                WriteLogFile(strEr);
                Lemon3.Messages.L3Msg.MyMsg(strEr);
                return null;
            }
        }
        public bool LoadUserControlContent(L3Page _PageLemon3, ref L3UserControl _UserControlContent)
        {
            try
            {
                LoadAllDLLDevExpress();
                Object oCtrl = GetContentControl(this.FormID, true);

                _UserControlContent = (L3UserControl)oCtrl;

                if (_UserControlContent != null)
                {
                    _PageLemon3.Content = _UserControlContent;
                    UserControlContent = _UserControlContent;
                    this.PageLemon3 = _PageLemon3;
                    //_PageLemon3.Style = Lemon3.Styles.L3Styles.StyleWindows();
                    LAYOUT_SUPPORT = " (Layout: " + FormID + ")";
                }
                return true;
            }
            catch (Exception ex)
            {
                string strEr = "Error Load UserControl Content: " + ex.Message;
                WriteLogFile(strEr);
                Lemon3.Messages.L3Msg.MyMsg(strEr);
                return false;
            }
        }


        #region "SQL function"
        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLStoreD91P6666
        // # Created User: Lê Anh Vũ
        // # Created Date: 23/06/2021 07:58:52
        // #---------------------------------------------------------------------------------------------------
        public string SQLStoreD91P6666(int Mode)
        {
            return SQLStoreD91P6666(Mode, this.FormID);
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLStoreD91P6666
        // # Created User: Lê Anh Vũ
        // # Created Date: 23/06/2021 07:58:52
        // #---------------------------------------------------------------------------------------------------
        public string SQLStoreD91P6666(int Mode, string sFormID)
        {
            string sSQL = "";
            sSQL += ("-- Lay noi dung Layout" + Environment.NewLine);
            sSQL += "Exec D91P6666 ";
            sSQL += Lemon3.Data.L3SQLClient.SQLString(L3.UserID) + L3.COMMA; // UserID, varchar[50], NOT NULL
            sSQL += Lemon3.Data.L3SQLClient.SQLString(L3.STRLanguage) + L3.COMMA; // Language, varchar[2], NOT NULL
            sSQL += Lemon3.Data.L3SQLClient.SQLString(ModuleID) + L3.COMMA; // ModuleID, varchar[20], NOT NULL
            sSQL += Lemon3.Data.L3SQLClient.SQLString(FormTypeID) + L3.COMMA; // OriFormID, varchar[20], NOT NULL
            sSQL += Lemon3.Data.L3SQLClient.SQLString(sFormID) + L3.COMMA; // FormID, varchar[20], NOT NULL
            sSQL += Lemon3.Data.L3SQLClient.SQLNumber(Mode); // Mode, int, NOT NULL
            return sSQL;
        }


        #endregion


        #region "Extra function"
        private bool bLoadRef = false;
        private string[] ListDLLExtra = { "DevExpress.Xpf.LayoutControl.v17.1" };
        private void LoadAllDLLDevExpress()
        {
            if (bLoadRef) return;
            AssemblyName[] assemblies = Assembly.GetExecutingAssembly().GetReferencedAssemblies();
            foreach (AssemblyName dll in assemblies)
            {
                try
                {
                    if (dll.ToString().ToLower().Contains("devexpress"))
                    {
                        Assembly.Load(dll);
                    }
                }
                catch (Exception)
                {

                }
            }
            foreach (string sDLL in ListDLLExtra)
            {
                LoadDLLExtra(sDLL);
            }
            bLoadRef = true;
        }
        private void LoadDLLExtra(string sDLLName)
        {
            try
            {
                //Cần nghiên cứu lại cơ chế Add dynamic dựa vào file/table sql.
                Assembly.Load(sDLLName);
            }
            catch (Exception ex)
            {
                D99D0041.D99C0008.MsgL3(String.Format("Không tìm thấy DLL: {0} trong thư mục cài đặt", sDLLName));
                WriteLogFile(ex.Message);
            }
        }

        #endregion

    }
}
