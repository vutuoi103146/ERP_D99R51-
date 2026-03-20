using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using DevExpress.Xpf.Editors;
using System.Text.RegularExpressions;
using Lemon3.Functions;

namespace Lemon3.Controls.DevExp
{
    public class L3TextEdit : TextEdit
    {
        public L3TextEdit():base()
        {
            this.VerticalContentAlignment = System.Windows.VerticalAlignment.Top;
        }

        public string CharValidInput = ""; // Các ký tự đặc biệt cho nhập ở TextBox Mã

        /// <summary>
        /// Kiểm tra TextBox Nhập Mã/Công thức
        /// </summary>
        /// <param name="txtID">Control cần kiểm tra</param>
        /// <param name="iLength">Chiều dài nhập liệu</param>
        /// <param name="bFormula">Theo kiểu công thức (Default: False - cho Mã)</param>
        /// <remarks>Cho một textbox, đối số bFormula : Kiểu kiểm tra là Mã hay Công thức</remarks>
        public void CheckIdTextBoxG4(string sFormID, int iLength = 20, bool bFormula = false, string sCheckID = "")
        {
            this.CharacterCasing = System.Windows.Controls.CharacterCasing.Upper;
            this.MaxLength = iLength;

            if (bFormula == false)
                sCheckID += ":;\\{},()\"<>=&~|?";

            this.Tag = bFormula.ToString() + (string.IsNullOrEmpty(sCheckID) ? "" : " " + sCheckID).ToString();
            this.KeyDown += L3TextEdit_KeyDown;
            this.Validate += L3TextEdit_Validate;
        }
        public void CheckIdTextBox(int iLength = 20, bool bFormula = false)
        {
            //String sFormID = L3Control.GetL3Window(this).GetType().Name;
            //if (L3Module.CheckModuleG4(sFormID))
            //{
            //    CheckIdTextBoxG4(sFormID, iLength, bFormula); return;
            //}
            this.CharacterCasing = System.Windows.Controls.CharacterCasing.Upper;
            this.MaxLength = iLength;
            this.Tag = bFormula.ToString();
            this.KeyDown += L3TextEdit_KeyDown;
            this.Validate += L3TextEdit_Validate;
        }
        private string ReplaceCharactorEnter(string sInput)
        {
            string result = null;
            result = Regex.Replace(sInput, "\\s+", "");             //replace khoảng trắng thành rỗng
            result = Regex.Replace(result, "\\r\\n", "");             //replace ký tự xuống hàng thành rỗng
            int unicode = 10;
            char character = (char)unicode;
            string text = character.ToString();
            result = Regex.Replace(result, text, "");             //replace ký tự xuống hàng thành rỗng
            return result;
        }

        private int IndexIdCharactor(string str)
        {
            //  If str.Length > iLength Then Return -2 'vượt chiều dài
            //BackSpace: 8
            int iNum = 0;
            foreach (char c in str)
            {
                if (CharValidInput.Replace(" ", "").Contains(c)) // Nếu Mã cho nhập 1 số ký tự đặc biệt (VD: -)
                    continue;
                iNum = (int)c;
                //if (iNum == 10 || iNum == 13 || iNum < 33 || iNum > 127 || iNum == 37 || iNum == 39 || iNum == 42 || iNum == 43 || iNum == 45 || iNum == 47 || iNum == 91 || iNum == 93 || iNum == 94)
                if (iNum == 10 || iNum == 13 || iNum < 33 || iNum > 127 || iNum == 37 || iNum == 39 || iNum == 91 || iNum == 93 || iNum == 94)
                    return str.IndexOf(c);
            }
            return -1;
        }

       
        private int IndexFormulaCharactor(string str)
        {
            //  If str.Length > iLength Then Return -2 'vượt chiều dài
            //BackSpace: 8
            int iNum = 0;
            foreach (char c in str)
            {
                iNum = (int)Char.GetNumericValue(c);
                if (iNum < 33 || iNum > 127 || iNum == 94)
                    return str.IndexOf(c);
            }
            return -1;
        }   

        void L3TextEdit_Validate(object sender, ValidationEventArgs e)
        {
           if (this.IsReadOnly || this.IsEnabled == false)
                return;
            if (L3ConvertType.L3String(e.Value) == "") 
                return;
            this.Text = ReplaceCharactorEnter(this.Text);
            int posFrom = 0;
            if (L3ConvertType.L3Bool(this.Tag) == false)
            {
                posFrom = IndexIdCharactor(e.Value.ToString());
            }
            else
            {
                posFrom = IndexFormulaCharactor(this.Text);
            }
            int posTo = 1;
            switch (posFrom)
            {
                case -1:
                    //thỏa điều kiện
                    break;
                case -2:
                    //Vượt chiều dài
                    break;
                default:
                    //vi phạm
                    D99D0041.D99C0008.MsgL3(Lemon3.Resources.L3Resource.rL3("Ma_co_ky_tu_khong_hop_le"));
                    this.Focus();
                    e.IsValid = false;
                    this.Select(posFrom, posTo);
                    break;
            }
        }

        void L3TextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.LeftAlt && e.Key != Key.RightAlt) return;
            if (e.Key == Key.N)
            {
                this.Tag = this.Tag.ToString() + "; true";
            }
        }
    }
}
