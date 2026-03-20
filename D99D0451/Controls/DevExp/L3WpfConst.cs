using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Lemon3.Controls.DevExp
{
    public class L3WpfConst
    {
        #region "Các vấn đề về Themes"

        private static Theme _L3Theme = null;
        public static Theme L3Theme
        {
            get
            {
                if (_L3Theme == null)
                {
                    string sThemeFullName = "DevExpress.Xpf.Themes.Lemon3OfficeBlue.v17.1";
                    string sThemeName = "Lemon3OfficeBlue";
                    string sFolder = L3.ApplicationSetup;
                    if (sFolder == "") sFolder = Environment.CurrentDirectory;
                    if (System.IO.File.Exists(sFolder + @"\" + sThemeFullName + ".dll"))
                    {
                        _L3Theme = new Theme(sThemeName, sThemeFullName);
                        L3Theme.AssemblyName = sThemeFullName;
                        Theme.RegisterTheme(_L3Theme);
                    }
                    else
                    {
                        //MessageBox.Show("Không tìm thấy DLL: " + L3.ApplicationSetup + @"\" + sThemeFullName + ".dll" + " trong thư mục cài đặt", "Lemon3", System.Windows.MessageBoxButton.OK, MessageBoxImage.Information);
                        Lemon3.IO.L3LogFile.WriteLogFile("Không tìm thấy Theme " + sThemeName);
                        try
                        {
                            _L3Theme = DevExpress.Xpf.Core.Theme.Office2016White;
                        }
                        catch (Exception)
                        {
                            _L3Theme = null;
                            Lemon3.IO.L3LogFile.WriteLogFile("Không tìm thấy Theme Office2016White");
                        }
                    }
                }
                return _L3Theme;
            }
        }
        #endregion
       
    }
}
