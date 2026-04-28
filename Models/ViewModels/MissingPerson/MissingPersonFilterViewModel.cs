namespace DaNangSafeMap.Models.ViewModels.MissingPerson
{
    /// <summary>
    /// Bộ lọc + kết quả cho trang danh sách Tìm người (/MissingPerson).
    /// Giữ lại giá trị filter để view re-render ô input/select đúng trạng thái.
    /// </summary>
    public class MissingPersonListViewModel
    {
        public List<DaNangSafeMap.Models.Entities.MissingPerson> Items { get; set; } = new();

        // Search & Filter
        public string? Q { get; set; }
        public string? AgeGroup { get; set; }      // child | teen | adult | senior | (null=all)
        public string? Gender { get; set; }        // Nam | Nữ | Khác | (null=all)
        public string? TimeRange { get; set; }     // h24 | h72 | over72 | (null=all)
        public string? Sort { get; set; }          // newest (mặc định) | near | urgent

        // Toạ độ user (chỉ dùng khi sort=near). Không persist.
        public double? UserLat { get; set; }
        public double? UserLng { get; set; }

        // Tổng count toàn bộ active (không bị filter) để hiển thị stats
        public int TotalCount { get; set; }
        public int SearchingCount { get; set; }
        public int FoundCount { get; set; }
    }
}
