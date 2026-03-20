using D99D0041;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using Lemon3.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Lemon3.Controls.DevExp
{
    public class L3Window : DXWindow
    {
        //private static bool IsActiveLang = false;
        public L3Window()
            : base()
        {
            try
            {
                ThemeManager.SetTheme(this, L3WpfConst.L3Theme);

                this.Icon = new System.Windows.Media.Imaging.BitmapImage(new Uri(L3.ApplicationSetup + @"/Bitmap/Lemon3.ico"));
            }
            catch (Exception)
            { }
            this.Style = Lemon3.Styles.L3Styles.StyleWindows();
            GridControlLocalizer.Active = new L3GridControlLocalizer();
            EditorLocalizer.Active = new L3EditorLocalizer();
        }
        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TraversalRequest tRequest = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement keyboardFocus = Keyboard.FocusedElement as UIElement;

                if (keyboardFocus != null)
                {
                    keyboardFocus.MoveFocus(tRequest);
                }

                e.Handled = true;
            }
            base.OnKeyDown(e);
        }
        public static Object CallWindowDialogFromPage(string sDLLName, string sFormActive)
        {
            return CallWindowDialogFromPage(sDLLName, sFormActive, null);
        }
        public static Object CallWindowDialogFromPage(string sDLLName, string sFormActive, StructureProperties[] arrPro)
        {
            return CallWindows(sDLLName, sFormActive, 1, arrPro);
        }


        public static Object CallWindowFromPage(string sDLLName, string sFormActive)
        {
            return CallWindowFromPage(sDLLName, sFormActive, null);
        }
        public static Object CallWindowFromPage(string sDLLName, string sFormActive, StructureProperties[] arrPro)
        {
            return CallWindows(sDLLName, sFormActive, 0, arrPro);
        }

        private static string FormID = "";
        public static void SetProperties(L3Page l3Page, string properties, object value)
        {
            try
            {
                System.Reflection.PropertyInfo info = l3Page.GetType().GetProperty(properties.Trim());
                if (info != null)
                {
                    info.SetValue(l3Page, value, null/* TODO Change to default(_) if this is not a reference type */);
                    if (FormID != l3Page.Name)
                        L3LogFile.WriteLogFile(string.Format("The parameters of {0} ({1}) :", l3Page.Name, l3Page.GetType().Namespace), "LogParaDLL.log", false);
                    L3LogFile.WriteLogFile(string.Format("'{0}' = '{1}'", properties, Lemon3.Functions.L3ConvertType.L3String(value)), "LogParaDLL.log", true);
                    FormID = l3Page.Name;
                }
            }
            catch (Exception ex)
            {
                D99C0008.Msg("DLL: " + ex.Message);
            }
        }
        private static Object CallWindows(string sDLLName, string sFormActive, int iStatus, StructureProperties[] arrPro)
        {

            Window frm = Lemon3.IO.L3CallDLL.GetWindowFromFormID(sFormActive);
            if (frm != null)
            {
                frm.Activate();
                return frm;
            }
            if (sFormActive == "")
            {
                D99D0041.D99C0008.Msg(sFormActive + " invalid");
                return null;
            }
            try
            {
                string file = (new System.Uri(Assembly.GetExecutingAssembly().CodeBase)).LocalPath;
                string dirName = new System.IO.DirectoryInfo(file).Parent.FullName;
                // MessageBox.Show("B1: " & dirName & "\" & sDLLName & ".dll")
                System.Reflection.Assembly ass = System.Reflection.Assembly.LoadFrom(string.Format(@"{0}\{1}.dll", dirName, sDLLName));

                var FormInstanceType = ass.GetType(string.Format("{0}.{1}", sDLLName, sFormActive));
                L3Page l3Page = null/* TODO Change to default(_) if this is not a reference type */;
                L3Window l3Window = null;
                try
                {
                    object objRef = Activator.CreateInstance(FormInstanceType);
                    if (objRef is L3Page)
                    {
                        l3Page = (L3Page)objRef;
                    }
                    else
                    {
                        l3Window = (L3Window)objRef;
                        L3CallDLL oCallDLL = new L3CallDLL();
                        switch (iStatus)
                        {
                            case 0:
                                {
                                   return oCallDLL.CallWindowShow(l3Window, sDLLName, sFormActive, arrPro);
                                 }
                            case 1:
                                {
                                  return  oCallDLL.CallWindowShowDialog(sDLLName, sFormActive, arrPro);
                                }
                        }
                        return null;
                        

                    }
                    
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("CreateInstance"))
                        D99C0008.MsgL3(string.Format("Not exist form {0} in {1} dll", sFormActive, sDLLName), L3MessageBoxIcon.Exclamation);
                    else
                        D99C0008.MsgL3(ex.Message, L3MessageBoxIcon.Exclamation);
                    return null;
                }

                if (arrPro != null)
                {
                    for (int i = 0; i <= arrPro.Length - 1; i++)
                        SetProperties(l3Page, arrPro[i].properties, arrPro[i].value);
                }
                switch (iStatus)
                {
                    case 0:
                        {
                            CallWindowFromPage(l3Page);
                            break;
                        }

                    case 1:
                        {
                            CallWindowDialogFromPage(l3Page);
                            break;
                        }


                }
                return l3Page;
            }
            catch (Exception ex)
            {
                if (System.IO.File.Exists(string.Format(@"{0}\{1}.dll", L3.ApplicationSetup, sDLLName)) == false)
                    D99C0008.MsgL3(string.Format(@"Not exist file {0}\{1}.dll", L3.ApplicationSetup, sDLLName), L3MessageBoxIcon.Exclamation);
                else
                    D99C0008.Msg(ex.Message);
            }
            return null;
        }
        private class TagTilte
        {
            public L3Page Page;
            public L3Window Window;
        }

        private static void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            System.Windows.Threading.DispatcherTimer dispatcherTimer = (System.Windows.Threading.DispatcherTimer)sender;
            TagTilte page = (TagTilte)dispatcherTimer.Tag;
            page.Window.Title = page.Page.Title;

        }
        public static L3Window CallWindowDialogFromPage(L3Page l3Page)
        {
            return CallWindowFromPage(l3Page, 1);
        }

        public static L3Window CallWindowFromPage(L3Page l3Page)
        {
            return CallWindowFromPage(l3Page, 0);
        }
        public static object CallShowDialogD89F4000(string sMenuItem)
        {
            return CallShowDialogD89F4000(sMenuItem, "");
        }

        public static object CallShowDialogD89F4000(string sMenuItem, string sParameters)
        {
            return CallD89F4000(sMenuItem, true, sParameters);
        }

        private static object CallD89F4000(string sMenuItem, bool bShowDialog, string sParameters)
        {
            object l3Page;
            string sSQL;
            sSQL = "SELECT * FROM Lemonsys..D00T0147 " + Environment.NewLine;
            sSQL += string.Format("WHERE MenuItemID = {0}", Lemon3.Data.L3SQLClient.SQLString(sMenuItem));
            System.Data.DataTable dtTemp = Lemon3.Data.L3SQLServer.ReturnDataTable(sSQL);
            if (dtTemp == null || dtTemp.Rows.Count == 0)
            {
                Clipboard.Clear();
                Clipboard.SetText(sSQL);
                D99C0008.MsgL3(Lemon3.Resources.L3Resource.rL3("MSG000019") + Environment.NewLine + Lemon3.Resources.L3Resource.rL3("MSG000043"));
                return null;
            }
            string sXMlContent, sXAMLContent;
            sXMlContent = Lemon3.Functions.L3DataTable.GetValue(dtTemp, "XMlContent");
            sXAMLContent = Lemon3.Functions.L3DataTable.GetValue(dtTemp, "XAMlContent");
            StructureProperties[] arrPro = null;
            L3CallDLL oCallDLL = new L3CallDLL();

            oCallDLL.SetProperties(ref arrPro, "XAMLContent", sXAMLContent);
            oCallDLL.SetProperties(ref arrPro, "Parameters", sParameters);
            oCallDLL.SetProperties(ref arrPro, "XMLContent", sXMlContent);
            if (bShowDialog)
            {
                l3Page = CallWindowDialogFromPage("D89D4951", "D89F4000", arrPro);
            }
            else
            {
                l3Page = CallWindowFromPage("D89D4951", "D89F4000", arrPro);
            }

            return l3Page;
        }
        public static object CallShowD89F4000(string sMenuItem)
        {
            return CallShowD89F4000(sMenuItem, "");
        }
        public static object CallShowD89F4000(string sMenuItem, string sParameters)
        {
            return CallD89F4000(sMenuItem, false, sParameters);
        }

        public static L3Window CallWindowFromPage(L3Page l3Page, int istatus)
        {
            L3Window frm = new L3Window();
            frm.Name = l3Page.GetType().Name;
            TagTilte _TagTilte = new TagTilte();
            _TagTilte.Page = l3Page;
            _TagTilte.Window = frm;
            System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
            dispatcherTimer.Tag = _TagTilte;
            dispatcherTimer.Tick += dispatcherTimer_Tick;
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
            dispatcherTimer.Start();
            if (l3Page.ReSizeMode)
            {
                l3Page.Width = Double.NaN;
                l3Page.Height = Double.NaN;
                if (l3Page.FullScreen) frm.WindowState = WindowState.Maximized;
            }
            else
            {
                frm.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                frm.ResizeMode = ResizeMode.NoResize;
                frm.SizeToContent = SizeToContent.WidthAndHeight;
            }
            frm.Content = l3Page;
            if (istatus == 0)
            {
                System.Windows.Forms.Integration.ElementHost.EnableModelessKeyboardInterop(frm);
                frm.Show();
            }
            else
            {
                frm.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                frm.SizeToContent = SizeToContent.WidthAndHeight;
                frm.ShowDialog();
            }
            return frm;
        }
        public void SetBackColorObligatory(Control[] control, GridColumn[] gridColumn)
        {
            L3Control.SetBackColorObligatory(control);
            L3GridControl.SetBackColorObligatory(gridColumn);
        }


        public static void ShowSysInforForm(L3GridControl tdbg)
        {
            if (tdbg.VisibleRowCount < 1) return;
            try
            {
                ShowSysInforForm(tdbg.GetFocusedRowCellValue("CreateUserID").ToString(), tdbg.GetFocusedRowCellValue("CreateDate").ToString(), tdbg.GetFocusedRowCellValue("LastModifyUserID").ToString(), tdbg.GetFocusedRowCellValue("LastModifyDate").ToString());
            }
            catch
            {

            }
        }
        public static void ShowSysInforForm(string CreateUserValue, string CreateDateValue, string LastModifyUserValue, string LastModifyDateValue)
        {
            Lemon3.Forms.D99F0005 frm = new Forms.D99F0005();
            frm.CreateUserValue = CreateUserValue;
            frm.CreateDateValue = CreateDateValue;
            frm.LastModifyDateValue = LastModifyDateValue;
            frm.LastModifyUserValue = LastModifyUserValue;
            frm.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            frm.ShowActivated = true;
            frm.ShowDialog();
        }
    }
}
