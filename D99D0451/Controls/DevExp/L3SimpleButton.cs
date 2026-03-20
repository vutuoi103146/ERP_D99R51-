using DevExpress.Xpf.Core;
using Lemon3.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media.Imaging;

namespace Lemon3.Controls.DevExp
{
    public enum ImageType
    {
        Save = 0,
        NotSave = 1,
        Next = 2,
        Print = 3,
        Filter = 4,
        Close = 5,
        Refresh = 6,
        Calculate = 7,
        Apply,
        Edit,
        New
    }
    public class L3SimpleButton : SimpleButton
    {
        private static S3Content GetURI(ImageType imageType)
        {
            S3Content content = new S3Content();
            switch (imageType)
            {
                case ImageType.Save:
                    content.URI =  "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Save.png";
                    content.Text =L3Resource.ConvertStringHotkeyToWPF( L3Resource.rL3("_Luu"));
                    break;
                case ImageType.NotSave:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/SaveAndClose.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF( L3Resource.rL3("_Khong_luu"));
                    break;
                case ImageType.Next:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/SaveAndNew.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Luu_va_Nhap__tiep"));
                    break;
                case ImageType.Edit:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Edit.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Sua"));
                    break;
                case ImageType.Filter:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Filter.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Loc")) + " (F5)";
                    break;
                case ImageType.Close:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Close.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Do_ng"));
                    break;
                case ImageType.Print:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Print.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("In"));
                    break;
                case ImageType.Refresh:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Refresh.png";
                    content.Text ="";
                    break;
                case ImageType.Calculate:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Calculate.png";
                    content.Text = L3Resource.rL3("Tinh");
                    break;
                case ImageType.Apply:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/Apply.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("_Chon"));
                    break;
                case ImageType.New:
                    content.URI = "pack://application:,,,/D99D0451;component/Bitmaps/ICONS/New.png";
                    content.Text = L3Resource.ConvertStringHotkeyToWPF(L3Resource.rL3("Nhap_tiepU"));
                    break;

                default:
                    content = null;
                    break;
            };
            return content;
        }
        private class S3Content
        {
            public string URI;
            public string Text;
        }
        public void SetImage(ImageType imageType)
        {
            S3Content content = GetURI(imageType);
            if (content == null) return;
            BitmapImage ico = new BitmapImage();
            ico.BeginInit();
            ico.UriSource = new Uri(content.URI);
            ico.EndInit();
            this.Glyph = ico;
            if (content.Text !="") this.Content = content.Text;
        }
        public static void SetImage(L3SimpleButton btnSave, L3SimpleButton btnNext, L3SimpleButton btnNotSave)
        {
           if (btnSave != null)
           {
               btnSave.SetImage(ImageType.Save);
           }
           if (btnNext != null)
           {
               btnNext.SetImage(ImageType.Next);
           }
           if (btnNotSave != null)
           {
               btnNotSave.SetImage(ImageType.NotSave);
           }
        }

        public static void SetImage(L3SimpleButton btnSave, L3SimpleButton btnClose)
        {
            if (btnSave != null)
            {
                btnSave.SetImage(ImageType.Save);
            }
            if (btnClose != null)
            {
                btnClose.SetImage(ImageType.Close);
            }
        }
    }
}
