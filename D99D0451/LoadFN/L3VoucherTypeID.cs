using DevExpress.Xpf.Grid.LookUp;
using Lemon3.Controls.DevExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.LoadFN 
{
   public class L3VoucherTypeID : L3VoucherTypeIDBase
    {
       public static void LoadVoucherTypeID(LookUpEdit tdbcVoucherTypeID, String sModule_xx,  String sEditVoucherTypeID )
       {
           LoadVoucherTypeID(tdbcVoucherTypeID, sModule_xx, sEditVoucherTypeID, L3.IsUniCode);
       }
       public static void LoadVoucherTypeID(LookUpEdit tdbcVoucherTypeID, String sModule_xx, String sEditVoucherTypeID, bool bUseUnicode)
       {
           L3DataSource.LoadDataSource(tdbcVoucherTypeID, ReturnTableVoucherTypeID(sModule_xx, sEditVoucherTypeID, bUseUnicode), bUseUnicode);
       }
    }
}
