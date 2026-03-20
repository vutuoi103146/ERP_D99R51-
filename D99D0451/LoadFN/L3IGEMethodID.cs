using Lemon3.Controls.DevExp;
using Lemon3.Data;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Lemon3.LoadFN
{

    public class L3IGEMethodID
    {

        public struct MethodAuto
        {
            public string Code;
            public string SelectionID;
        }

        public static DataTable ReturnTableIGEMethodID(string sModuleID, string sFormID, string sDivisionID = "", string sEditIGEMethodID = "")
        {
            return ReturnTableIGEMethodID(sModuleID, sFormID, sDivisionID, sEditIGEMethodID, "IGEMethodID", "IGEMethodName");
        }

        /// <summary>
        ///         ''' lấy dữ liệu PP tạo mã
        ///         ''' </summary>
        ///         ''' <param name="tdbcVoucherTypeID"></param>
        ///         ''' <param name="sModuleID">xx: 2 ký tự của module</param>
        ///         ''' <param name="sFormID"></param>
        ///         ''' <param name="sDivisionID"></param>
        ///         ''' <param name="sEditIGEMethodID">giá trị khi sửa</param>
        ///         ''' <returns></returns>
        ///         ''' <remarks></remarks>
        public static DataTable ReturnTableIGEMethodID(string sModuleID, string sFormID, string sDivisionID = "", string sEditIGEMethodID = "", string sIDColumn = "IGEMethodID", string sNameColumn = "IGEMethodName" )
        {

            if (sDivisionID == "") sDivisionID = L3.DivisionID;
            string sSQL = "--Do nguon PP tao phieu" + Environment.NewLine + "SELECT 	IGEMethodID as " + sIDColumn + ", IGEMethodNameU  As " + sNameColumn + ",  Defaults, FormulaU As Formula" + Environment.NewLine + "FROM 		D91T0045 WITH(NOLOCK)" + Environment.NewLine + "WHERE 		ModuleID = " + L3SQLClient.SQLString(sModuleID) + " And Disabled = 0 " + " And FormID =   " + L3SQLClient.SQLString(sFormID) + Environment.NewLine + " And (DivisionID = " + L3SQLClient.SQLString(sDivisionID) + " Or DivisionID = '' )" + Environment.NewLine;
            if (sEditIGEMethodID != "")
                sSQL += " Or IGEMethodID = " + L3SQLClient.SQLString(sEditIGEMethodID) + Environment.NewLine; // Ánh Sửa 07/07/2017
            // If sEditIGEMethodID <> "" Then sSQL &= " Or " & ID & " = " & SQLString(sEditIGEMethodID) & vbCrLf
            sSQL += " ORDER BY 	" + sIDColumn;
            return L3SQLServer.ReturnDataTable(sSQL);
        }

        public static bool CheckIGEMethodID(string VoucherTableName, string VoucherIGE, string VoucherNo, string ModuleID_xx)
        {
            string sMess = "";
            return CheckIGEMethodID(VoucherTableName, VoucherIGE, VoucherNo, ModuleID_xx, ref sMess);
        }

        public static bool CheckIGEMethodID(string VoucherTableName, string VoucherIGE, string VoucherNo, string ModuleID_xx, ref string sMessage)
        {
            DataTable dtCheck = L3SQLServer.ReturnDataTable(SQLStoreD91P9114(VoucherTableName, VoucherIGE, VoucherNo, ModuleID_xx));
            if (dtCheck.Rows.Count == 0 || dtCheck.Rows[0]["Status"].ToString() != "0")
            {
                sMessage = dtCheck.Rows[0]["Message"].ToString();
                return false;
            }
            return true;
        }


        /// <summary>
        ///         ''' Load combo PP tạo mã
        ///         ''' </summary>
        ///         ''' <param name="tdbcIGEMethodID"></param>
        ///         ''' <param name="sModuleID">xx: 2 ký tự</param>
        ///         ''' <param name="sFormID"></param>
        ///         ''' <param name="sDivisionID"></param>
        ///         ''' <param name="sEditIGEMethodID"></param>
        ///         ''' <remarks></remarks>
        public static void LoadtdbcIGEMethodID(L3LookUpEdit tdbcIGEMethodID, string sModuleID, string sFormID, string sDivisionID = "", string sEditIGEMethodID = "",  string sIDColumn = "IGEMethodID", string sNameColumn = "IGEMethodName" )
        {
            DataTable dtVoucher = ReturnTableIGEMethodID(sModuleID, sFormID, sDivisionID, sEditIGEMethodID, sIDColumn, sNameColumn);
            L3DataSource.LoadDataSource(tdbcIGEMethodID, dtVoucher);
            DataRow[] dr = dtVoucher.Select("Defaults =1");
            if (dr.Length == 0)  return;
            tdbcIGEMethodID.EditValue = dr[0][sIDColumn]; // dr(0).Item("IGEMethodID")
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLStoreD91P9114
        // # Created User: THANHHUYEN
        // # Created Date: 13/11/2014 06:20:42
        // #---------------------------------------------------------------------------------------------------
        private static string SQLStoreD91P9114(string VoucherTableName, string VoucherIGE, string VoucherNo, string ModuleID = "27")
        {
            string sSQL = "";
            sSQL += ("-- Kiem tra trung so phieu" + Environment.NewLine);
            sSQL += "Exec D91P9114 ";
            sSQL += L3SQLClient.SQLString(L3.DivisionID) + L3.COMMA; // DivisionID, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(ModuleID) + L3.COMMA; // ModuleID, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(VoucherTableName) + L3.COMMA; // VoucherTableName, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(VoucherIGE) + L3.COMMA; // VoucherIGE, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(VoucherNo) + L3.COMMA; // VoucherNo, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(L3.STRLanguage); // Language, varchar[50], NOT NULL
            return sSQL;
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLDeleteD91T1000
        // # Created User: Nguyễn Thị Ánh
        // # Created Date: 01/07/2014 09:50:19
        // #---------------------------------------------------------------------------------------------------
        private static string SQLDeleteD91T1000(string sModuleID, string sFormID)
        {
            string sSQL = "";
            sSQL += "Delete From D91T1000";
            sSQL += " Where ModuleID = " + L3SQLClient.SQLString(sModuleID) + " AND FormID  = " + L3SQLClient.SQLString(sFormID);
            sSQL += " AND UserID  = " + L3SQLClient.SQLString(L3.UserID) + " AND HostID =  " + L3SQLClient.SQLString(Environment.MachineName);
            return sSQL;
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLInsertD91T1000
        // # Created User: Nguyễn Thị Ánh
        // # Created Date: 01/07/2014 09:52:32
        // #---------------------------------------------------------------------------------------------------
        private static StringBuilder SQLInsertD91T1000(string sModuleID, string sFormID, MethodAuto stMethod)
        {
            StringBuilder sSQL = new StringBuilder();
            sSQL.Append("Insert Into D91T1000(");
            sSQL.Append("UserID, HostID, ModuleID, FormID, Code, SelectionID");
            sSQL.Append(") Values(" + Environment.NewLine);
            sSQL.Append(L3SQLClient.SQLString(L3.UserID) + L3.COMMA); // UserID, varchar[50], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(Environment.MachineName) + L3.COMMA); // HostID, varchar[50], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(sModuleID) + L3.COMMA); // ModuleID, varchar[50], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(sFormID) + L3.COMMA); // FormID, varchar[50], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(stMethod.Code) + L3.COMMA); // Code, varchar[50], NOT NULL
            sSQL.Append(L3SQLClient.SQLString(stMethod.SelectionID)); // SelectionID, varchar[50], NOT NULL
            sSQL.Append(")");

            return sSQL;
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLStoreD91P1000
        // # Created User: Nguyễn Thị Ánh
        // # Created Date: 01/07/2014 09:57:27
        // #---------------------------------------------------------------------------------------------------
        private static string SQLStoreD91P1000(string sModuleID, string sFormID, string IGEMethodID, int NewLastKey = 0)
        {
            string sSQL = "";
            sSQL += ("-- Sinh Ma cap nhat" + Environment.NewLine);
            sSQL += "Exec D91P1000 ";
            sSQL += L3SQLClient.SQLString(L3.DivisionID) + L3.COMMA; // DivisionID, varchar[20], NOT NULL
            sSQL += L3SQLClient.SQLString(L3.UserID) + L3.COMMA; // UserID, varchar[20], NOT NULL
            sSQL += L3SQLClient.SQLNumber(L3.TranMonth) + L3.COMMA; // TranMonth, int, NOT NULL
            sSQL += L3SQLClient.SQLNumber(L3.TranYear) + L3.COMMA; // TranYear, int, NOT NULL
            sSQL += L3SQLClient.SQLString(L3.STRLanguage) + L3.COMMA; // Language, varchar[20], NOT NULL
            sSQL += L3SQLClient.SQLString(sFormID) + L3.COMMA; // FormID, varchar[20], NOT NULL
            sSQL += L3SQLClient.SQLString(sModuleID) + L3.COMMA; // ModuleID, varchar[20], NOT NULL
            sSQL += L3SQLClient.SQLString(IGEMethodID) + L3.COMMA; // IGEMethodID, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLNumber(0) + L3.COMMA; // AutoCreateName, tinyint, NOT NULL
            sSQL += L3SQLClient.SQLNumber(50) + L3.COMMA; // Length, tinyint, NOT NULL
            sSQL += L3SQLClient.SQLNumber(1) + L3.COMMA; // CodeTable, tinyint, NOT NULL
            sSQL += L3SQLClient.SQLNumber(0) + L3.COMMA; // IsD07F0011, tinyint, NOT NULL
            sSQL += L3SQLClient.SQLNumber(NewLastKey); // NewLastKey, int, NOT NULL
            return sSQL;
        }

        public static string CreateIGEMethodID(string IGEMethodID, string sModuleID, string sFormID, ref DataRow drD91P1000, params MethodAuto[] strMethod)
        {
            StringBuilder sSQL = new StringBuilder();
            sSQL.Append(SQLDeleteD91T1000(sModuleID, sFormID) + Environment.NewLine);
            for (int i = 0; i <= strMethod.Length - 1; i++)
                sSQL.Append(SQLInsertD91T1000(sModuleID, sFormID, strMethod[i]).ToString() + Environment.NewLine);
            sSQL.Append(SQLStoreD91P1000(sModuleID, sFormID, IGEMethodID) + Environment.NewLine);
            sSQL.Append(SQLDeleteD91T1000(sModuleID, sFormID));
            DataTable dtCheck = null/* TODO Change to default(_) if this is not a reference type */;
            L3SQLServer.CheckStore(sSQL.ToString(), "", ref dtCheck);
            string sRet = "";
            if (dtCheck.Rows.Count > 0)
            {
                drD91P1000 = dtCheck.Rows[0];
                if (L3ConvertType.L3Int(drD91P1000["Status"]) == 0)
                    sRet = drD91P1000["ID"].ToString();
            }
            return sRet;
        }

        public static string CreateIGEMethodID(int NewLastKey, string IGEMethodID, string sModuleID, string sFormID, ref DataRow drD91P1000, params MethodAuto[] strMethod)
        {
            StringBuilder sSQL = new StringBuilder();
            sSQL.Append(SQLDeleteD91T1000(sModuleID, sFormID) + Environment.NewLine);
            for (int i = 0; i <= strMethod.Length - 1; i++)
                sSQL.Append(SQLInsertD91T1000(sModuleID, sFormID, strMethod[i]).ToString() + Environment.NewLine);
            sSQL.Append(SQLStoreD91P1000(sModuleID, sFormID, IGEMethodID, NewLastKey) + Environment.NewLine);
            sSQL.Append(SQLDeleteD91T1000(sModuleID, sFormID));
            DataTable dtCheck = null/* TODO Change to default(_) if this is not a reference type */;
            L3SQLServer.CheckStore(sSQL.ToString(), "",ref dtCheck);
            string sRet = "";
            if (dtCheck.Rows.Count > 0)
            {
                drD91P1000 = dtCheck.Rows[0];
                if (L3ConvertType.L3Int(drD91P1000["Status"]) == 0)
                    sRet = drD91P1000["ID"].ToString();
            }
            return sRet;
        }

        // #---------------------------------------------------------------------------------------------------
        // # Title: SQLStoreD91P1002
        // # Created User: Nguyễn Thị Ánh
        // # Created Date: 01/07/2014 10:25:58
        // #---------------------------------------------------------------------------------------------------
        private static string SQLStoreD91P1002(string sModuleID, string sFormID, DataRow drD91P1000)
        {
            string sSQL = "";
            sSQL += ("-- --Cap nhat LastKey va KeyString vao bang D91T1001" + Environment.NewLine);
            sSQL += "Exec D91P1002 ";
            sSQL +=  L3SQLClient.SQLString(L3.UserID) + L3.COMMA; // UserID, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(sModuleID) + L3.COMMA; // ModuleID, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(sFormID) + L3.COMMA; // FormID, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLString(drD91P1000["KeyString"]) + L3.COMMA; // KeySting, varchar[50], NOT NULL
            sSQL += L3SQLClient.SQLNumber(drD91P1000["LastKey"]); // LastKey, int, NOT NULL
            return sSQL;
        }

        public static void UpdateIGEMethodID(string sModuleID, string sFormID, DataRow drD91P1000)
        {
            if (drD91P1000 == null)
                return;
            try
            {
               L3SQLServer.ExecuteSQL(SQLStoreD91P1002(sModuleID, sFormID, drD91P1000));
            }
            catch (Exception ex)
            {
                Lemon3.Messages.L3Msg.MyMsg(ex.Message);
            }
        }

    }
}
