using Lemon3.Controls.DevExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Lemon3.LoadFN
{
    public class L3CurrencyID : L3CurrencyIDBase
    {
        public static void LoadCurrencyID(DependencyObject tdbcCurrencyID )
        {
            L3DataSource.LoadDataSource(tdbcCurrencyID, ReturnTableCurrencyID(), L3.IsUniCode);
        }
        public static void LoadCurrencyIDALL(DependencyObject tdbcCurrencyID)
        {
            L3DataSource.LoadDataSource(tdbcCurrencyID, ReturnTableCurrencyIDAll(), L3.IsUniCode);
        }
        public static void LoadCurrencyIDToDate(DependencyObject tdbcCurrencyID, String sDate)
        {
            String sSQL = SQLCurrencyID(sDate, EnumUnionAll.None, "");
            L3DataSource.LoadDataSource(tdbcCurrencyID, sSQL, L3.IsUniCode);
        }

    }
}
