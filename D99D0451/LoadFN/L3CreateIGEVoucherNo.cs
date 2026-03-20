using Lemon3.Controls.DevExp;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.LoadFN
{
    public class L3CreateIGEVoucherNo : L3CreateIGEVoucherNoBase
    {
        public String CreateIGEVoucherNo(L3LookUpEdit tdbc, bool FlagSave)
        {
            return CreateIGEVoucherNo(tdbc, FlagSave, "D91T0001");
        }

         public String CreateIGEVoucherNo(L3LookUpEdit tdbc, bool FlagSave, String TableName)
        {
            string strS1 = "";
            string strS2 = "";
            string strS3 = "";
            if (tdbc.ReturnValue("S1Type") != "0") strS1 = FindSxType(tdbc.ReturnValue("S1Type"), tdbc.ReturnValue("S1")).Trim();
            if (tdbc.ReturnValue("S2Type") != "0") strS2 = FindSxType(tdbc.ReturnValue("S2Type"), tdbc.ReturnValue("S2")).Trim();
            if (tdbc.ReturnValue("S3Type") != "0") strS3 = FindSxType(tdbc.ReturnValue("S3Type"), tdbc.ReturnValue("S3")).Trim();
            D99D0041.OutOrderEnum _outOrderEnum = (D99D0041.OutOrderEnum)L3ConvertType.L3Int( tdbc.ReturnValue("OutputOrder"));
            return IGEVoucherNo(FlagSave, gnNewLastKey, strS1, strS2, strS3, _outOrderEnum, L3ConvertType.L3Int(tdbc.ReturnValue("OutputLength")), tdbc.ReturnValue("Separator").Trim(), TableName);
        }
        public string CreateIGEVoucherNoNew(L3LookUpEdit tdbc, String sVoucherTableName,  String sVoucherIGE)
        {
            int S1Type = L3ConvertType.L3Int(tdbc.ReturnValue("S1Type"));
            int S2Type = L3ConvertType.L3Int(tdbc.ReturnValue("S2Type"));
            int S3Type = L3ConvertType.L3Int(tdbc.ReturnValue("S3Type"));
            string S1 = tdbc.ReturnValue("S1");
            string S2 = tdbc.ReturnValue("S2");
            string S3 = tdbc.ReturnValue("S3");
            int OutputOrder = L3ConvertType.L3Int(tdbc.ReturnValue("OutputOrder"));
            int OutputLength = L3ConvertType.L3Int(tdbc.ReturnValue("OutputLength"));
            string sSeparator = tdbc.ReturnValue("Separator").Trim();
            String igeVoucherID =  CreateIGEVoucherNoNew(sVoucherTableName, sVoucherIGE, S1Type, S1, S2Type, S2, S3Type, S3, OutputOrder, OutputLength, sSeparator);
            if (dtIGEVoucherID != null && dtIGEVoucherID.Rows.Count > 0) {
                tdbc.Tag = L3ConvertType.L3String(dtIGEVoucherID.Rows[0]["Lastkey"]);
            }
            return igeVoucherID;
        }

        public void DeleteVoucherNoD91T9111_Transaction(String sVoucherNo, String sVoucherTableName, String FieldNameVoucherNo, L3LookUpEdit tdbc,  bool bEditVoucherNo   )
        {
            String sAuto = tdbc.ReturnValue("Auto");
            String S1Type = tdbc.ReturnValue("S1Type");
            String S2Type = tdbc.ReturnValue("S2Type");
            String S3Type = tdbc.ReturnValue("S3Type");
            String S1 = tdbc.ReturnValue("S1");
            String S2 = tdbc.ReturnValue("S2");
            String S3 = tdbc.ReturnValue("S3");
            String sTag = L3ConvertType.L3String(tdbc.Tag) ;
            int OutputOrder = L3ConvertType.L3Int(tdbc.ReturnValue("OutputOrder"));
            int OutputLength = L3ConvertType.L3Int(tdbc.ReturnValue("OutputLength"));
            DeleteVoucherNoD91T9111_Transaction(sVoucherNo, sVoucherTableName, FieldNameVoucherNo, sAuto, S1Type, S1, S2Type, S2, S3Type, S3, OutputOrder, OutputLength, sTag, bEditVoucherNo);
        }
    }
}
