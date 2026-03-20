using DevExpress.Xpf.Grid;
using Lemon3.Controls.DevExp;
using Lemon3.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Lemon3.LoadFN
{
    public class L3AnalysisID : L3AnalysisIDBase
    {
        private class CheckAna
        {
            public bool AnaVisible { set; get; }
            public bool AnaValidate { set; get; }
            public int AnaLength { set; get; }
            public string AnaCategoryName { set; get; }
        }

        private bool isUseAna = false;

        private Dictionary< GridColumn, CheckAna> dicAnaCheck;

        private Dictionary<int, GridColumn> dicAna;
        public L3AnalysisID(GridColumn COL_Ana01ID, GridColumn COL_Ana02ID, GridColumn COL_Ana03ID, GridColumn COL_Ana04ID, GridColumn COL_Ana05ID, GridColumn COL_Ana06ID, GridColumn COL_Ana07ID, GridColumn COL_Ana08ID, GridColumn COL_Ana09ID, GridColumn COL_Ana10ID)
        {
            dicAna = new Dictionary<int, GridColumn>();
            dicAna.Add(1, COL_Ana01ID);
            dicAna.Add(2, COL_Ana02ID);
            dicAna.Add(3, COL_Ana03ID);
            dicAna.Add(4, COL_Ana04ID);
            dicAna.Add(5, COL_Ana05ID);
            dicAna.Add(6, COL_Ana06ID);
            dicAna.Add(7, COL_Ana07ID);
            dicAna.Add(8, COL_Ana08ID);
            dicAna.Add(9, COL_Ana09ID);
            dicAna.Add(10, COL_Ana10ID);
        }

        public bool LoadTDBGridAnalysisCaption(string ModuleID)
        {
          
            return LoadTDBGridAnalysisCaption(ModuleID, false);
        }
        public bool LoadTDBGridAnalysisCaption(string ModuleID, bool IsVisibleColumn)
        {
            DataTable dtRef = null;
            return LoadTDBGridAnalysisCaption(ModuleID, IsVisibleColumn, ref dtRef);
        }
        public bool LoadTDBGridAnalysisCaption(string ModuleID,  bool IsVisibleColumn, ref DataTable dt)
        {
            if (dt == null)
                dt = ReturnTableAnaCaption(ModuleID, L3.IsUniCode);
            return ProcessCaptionAna(dt, IsVisibleColumn);
        }
        public bool LoadTDBGridAnalysisCaption( string ModuleID, string AnaTypeID, int System, bool IsVisibleColumn, ref DataTable dt)
        {
            if (dt == null)
                dt = ReturnTableAnaCaption(ModuleID, AnaTypeID, System);
            return ProcessCaptionAna(dt, IsVisibleColumn);
        }
        private bool ProcessCaptionAna(DataTable dtAna,  bool IsVisibleColumn )
        {
            bool bUseAna = false;
            int i;
            GridColumn col;
            if (dtAna.Rows.Count >= 10 && dicAna !=null)
            {
                for (i = 0; i <= 9; i++)
                {
                    if  (!dicAna.ContainsKey(i+1) )  continue;
                    col = dicAna[i+1];
                    col.Header = dtAna.Rows[i]["AnaCategoryShort"];
                    col.Tag = Convert.ToBoolean(dtAna.Rows[i]["UseModule"]) & Convert.ToBoolean(dtAna.Rows[i]["AnaCategoryStatus"]);
                    if (dicAnaCheck == null) dicAnaCheck = new Dictionary<GridColumn,CheckAna>();
                    CheckAna checkAna = new CheckAna();
                    checkAna.AnaVisible =  Convert.ToBoolean(col.Tag);
                    if (!bUseAna && checkAna.AnaVisible) 
                        bUseAna = true;
                    checkAna.AnaValidate = Convert.ToBoolean(dtAna.Rows[i]["AnaCategoryValidate"]);
                   checkAna.AnaLength = Convert.ToInt16(dtAna.Rows[i]["AnaCategoryLength"]);
                    checkAna.AnaCategoryName= dtAna.Rows[i]["AnaCategoryName"].ToString();
                    dicAnaCheck.Add(col, checkAna);
                    if (IsVisibleColumn)
                        col.Visible = checkAna.AnaVisible;
                }
            }
            isUseAna = bUseAna;
            return bUseAna;
        }

        public void LoadTDBDropDownAna()
        {
            LoadTDBDropDownAna(false);
        }
        public void LoadTDBDropDownAna(bool bAddNew)
        {
            DataTable dt = null;
            LoadTDBDropDownAna(bAddNew, ref dt);
        }
        public void LoadTDBDropDownAna(bool bAddNew , ref DataTable dt)
        {
            LoadTDBDropDownAnaForDivision(bAddNew, ref dt);
        }
      
        public void LoadTDBDropDownAnaForDivision( bool bAddNew, ref DataTable dt)
        {
            if (dt == null)
                dt = ReturnTableAnaIDForDivision(bAddNew);
            try
            {
                foreach (var ele in dicAna)
                {
                    if (L3ConvertType.L3Bool(ele.Value.Tag))
                    {
                        L3LookUpEditSettings tdbd = (L3LookUpEditSettings)ele.Value.EditSettings;
                        L3DataSource.LoadDataSource(tdbd, L3DataTable.ReturnTableFilter(dt, String.Format("AnaCategoryID='K{0:00}' or AnaCategoryID='+'", ele.Key)));
                    }
                }
            }
            catch (Exception ex)
            {
                Lemon3.Messages.L3Msg.MyMsg("Error load source for Ana: " + ex.Message);
            }
            
        }
             
    }
}
