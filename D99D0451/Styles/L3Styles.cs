using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
namespace Lemon3.Styles
{
    public class L3Styles
    {

        private const string sStyleURI ="/D99D0451;component/Styles/Lemon3Style.xaml";  //Đường dẫn file xaml chuẩn 
        private static bool IsModify = false; //Biến lưu
        private static Style _StyleWindows = null;

        /// <summary>
        /// Lấy Style theo thiết lập cá nhân
        /// </summary>
        /// <param name="style"></param>
        /// <returns></returns>
        private static Style StyleOnPersional(Style style)
        {
            //Hiện tại lấy đúng theo file xaml.
            return style;
        }
        public static Style StyleWindows()
        {
            if (!IsModify )
            {
                _StyleWindows = StyleOnPersional(GetStyle(sStyleURI, "Lemon3Style"));
                IsModify = true;

            }
            return _StyleWindows;
        }
        public static ResourceDictionary GetResourceDictionary(string sURI)
        {
            try
            {
                ResourceDictionary myresourcedictionary = new ResourceDictionary();
                myresourcedictionary.Source =
               new Uri(sURI,
                   UriKind.RelativeOrAbsolute);
                return myresourcedictionary;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static Style GetStyle(String sURIResourceDictionary, string sTyleName)
        {
            ResourceDictionary myresourcedictionary = GetResourceDictionary(sURIResourceDictionary);
            if (myresourcedictionary !=null)
            {
                return GetStyle(myresourcedictionary, sTyleName);
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// Lấy Style trong thư mục chuẩn.
        /// </summary>
        /// <param name="sTyleName"></param>
        /// <returns></returns>
        public static Style GetStyle(string sTyleName)
        {
            return GetStyle(sStyleURI, sTyleName);
        }

        public static Style GetStyle(ResourceDictionary rs, string sTyleName)
        {
            try
            {
                return (Style) rs[sTyleName];
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static System.Windows.Media.SolidColorBrush ConvertColorToSolidColorBrush(System.Drawing.Color color)
        {
            return new SolidColorBrush(Color.FromArgb(color.A, color.R, color.G, color.B));
        }
        public static System.Windows.Media.SolidColorBrush ConvertStringToSolidColorBrush(string sColor)
        { 
            try
            {
                if (! sColor.Contains("#")) sColor = "#" + sColor;
                return (SolidColorBrush)new BrushConverter().ConvertFrom(sColor);
            }
            catch
            {
                return null;
            }
           
        }
        public static System.Windows.Media.SolidColorBrush GetColor_BackColor_HighLigh()
        {
            return ConvertColorToSolidColorBrush(L3.Grid_BackColor_HighLigh);
            //return new SolidColorBrush(Color.FromArgb(color.A, color.R, color.G, color.B));
        }

        internal static SolidColorBrush ConvertLongToSolidColorBrush(long p)
        {
            return ConvertColorToSolidColorBrush(System.Drawing.Color.FromArgb((int)p));
        }
    }
}
