using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lemon3.Controls.DevExp
{
    public class L3EditorLocalizer : EditorLocalizer
    {
        protected override void PopulateStringTable()
        {
            base.PopulateStringTable();
            if (L3.Language != EnumLanguage.Vietnamese)
            {
                CreateDefaultLocalizer();
                return;
            }
            AddString(EditorStringId.Apply, "Áp dụng");
            AddString(EditorStringId.OK, "Đồng ý");
            AddString(EditorStringId.Cancel, "Hủy");
            AddString(EditorStringId.FilterGroupAnd, "Và");
            AddString(EditorStringId.FilterGroupOr, "Hoặc");
            AddString(EditorStringId.FilterGroupNotAnd, "Không và");
            AddString(EditorStringId.FilterGroupNotOr, "Không hoặc");
            AddString(EditorStringId.FilterGroupAddCondition, "Thêm điều kiện lọc");
            AddString(EditorStringId.FilterGroupAddGroup, "Thêm nhóm");
            AddString(EditorStringId.FilterGroupRemoveGroup, "Xóa nhóm");
            AddString(EditorStringId.FilterGroupClearAll, "Xóa tất cả");


            AddString(EditorStringId.FilterClauseAnyOf, "Bất cứ");
            AddString(EditorStringId.FilterClauseBeginsWith, "Bắt đầu với");
            AddString(EditorStringId.FilterClauseBetween, "Giữa");
            AddString(EditorStringId.FilterClauseBetweenAnd, "và");
            AddString(EditorStringId.FilterClauseContains, "Có chứa");
            AddString(EditorStringId.FilterClauseEndsWith, "Kết thúc với");
            AddString(EditorStringId.FilterClauseEquals, "Bằng");
            AddString(EditorStringId.FilterClauseGreater, "Lớn hơn");
            AddString(EditorStringId.FilterClauseGreaterOrEqual, "Lớn hơn hoặc bằng");
            AddString(EditorStringId.FilterClauseIsNotNull, "Có giá trị");
            AddString(EditorStringId.FilterClauseIsNull, "Không có giá trị");
            AddString(EditorStringId.FilterClauseLess, "Nhỏ hơn");
            AddString(EditorStringId.FilterClauseLessOrEqual, "Nhỏ hơn hoặc bằng");
            AddString(EditorStringId.FilterClauseLike, "Giống");
            AddString(EditorStringId.FilterClauseNoneOf, "Không phải một trong những");
            AddString(EditorStringId.FilterClauseNotBetween, "Không giữa");
            AddString(EditorStringId.FilterClauseDoesNotContain, "Không chứa");
            AddString(EditorStringId.FilterClauseDoesNotEqual, "Không bằng");
            AddString(EditorStringId.FilterClauseNotLike, "Không giống");
            AddString(EditorStringId.FilterClauseIsNullOrEmpty, "Không có giá trị hoặc rỗng");
            AddString(EditorStringId.FilterClauseIsNotNullOrEmpty, "Có giá trị hoặc rỗng");
            AddString(EditorStringId.FilterEmptyValueText, "<" + "nhập giá trị" + ">");

            AddString(EditorStringId.FilterPanelEditFilter, "Sửa lọc");
            AddString(EditorStringId.FilterPanelClearFilter, "Xóa lọc");
            AddString(EditorStringId.FilterPanelEnableFilter, "Cho phép lọc");
            AddString(EditorStringId.FilterPanelDisableFilter, "Không cho phép lọc");
        }
    }
}
