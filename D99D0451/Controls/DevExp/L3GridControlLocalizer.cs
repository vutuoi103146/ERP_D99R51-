using DevExpress.Xpf.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.Controls.DevExp
{
    public class L3GridControlLocalizer : GridControlLocalizer
    {
        protected override void PopulateStringTable()
        {
            base.PopulateStringTable();
            if (L3.Language != EnumLanguage.Vietnamese)
            {
                CreateDefaultLocalizer();
                return;
            }

            //string sLang = "Kéo cột vào đây để nhóm dữ liệu";
            //if (L3.Language != EnumLanguage.Vietnamese) sLang = "AAAA";
            AddString(GridControlStringId.GridGroupPanelText, "Kéo cột vào đây để nhóm dữ liệu");
            AddString(GridControlStringId.MenuColumnClearFilter, "Xóa lọc");
            AddString(GridControlStringId.FilterEditorTitle, "Thiết lập lọc");
            AddString(GridControlStringId.PopupFilterAll, "(" + "Tất cả" + ")");
            AddString(GridControlStringId.PopupFilterBlanks, "(" + "Rỗng" + ")");
            AddString(GridControlStringId.PopupFilterNonBlanks, "(" + "Không rỗng" + ")");

            AddString(GridControlStringId.MenuColumnSortAscending, "Tăng dần");
            AddString(GridControlStringId.MenuColumnSortDescending, "Giảm dần");
            AddString(GridControlStringId.MenuColumnClearSorting, "Xóa sắp xếp");
            AddString(GridControlStringId.MenuColumnGroup, "Nhóm cột này");
            AddString(GridControlStringId.MenuColumnShowGroupPanel, "Hiển thị nhóm dữ liệu");
            AddString(GridControlStringId.MenuColumnShowColumnChooser, "Ẩn cột");
            AddString(GridControlStringId.MenuColumnBestFit, "Điều chỉnh độ rộng cột này");
            AddString(GridControlStringId.MenuColumnBestFitColumns, "Điều chỉnh độ rộng tất cả cột");
            AddString(GridControlStringId.MenuColumnFilterEditor, "Tùy chọn lọc");
            AddString(GridControlStringId.MenuColumnHideGroupPanel, "Ẩn nhóm dữ liệu");
            AddString(GridControlStringId.MenuColumnHideSearchPanel, "Ẩn tìm kiếm");
            AddString(GridControlStringId.MenuColumnShowSearchPanel, "Hiển thị tìm kiếm");
            AddString(GridControlStringId.MenuColumnUnGroup, "Hủy nhóm");

            AddString(GridControlStringId.MenuGroupPanelFullExpand, "Mở rộng nhóm");
            AddString(GridControlStringId.MenuGroupPanelFullCollapse, "Thu gọn nhóm");
            AddString(GridControlStringId.MenuGroupPanelClearGrouping, "Xóa nhóm dữ liệu");
            AddString(GridControlStringId.ColumnChooserCaption, "Ẩn cột");
            AddString(GridControlStringId.ColumnChooserDragText, "Kéo cột muốn ẩn vào đây");
        }
    }
}
