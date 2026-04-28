using DaNangSafeMap.Models.Entities;
using DaNangSafeMap.Models.ViewModels.MissingPerson;

namespace DaNangSafeMap.Services.Interfaces
{
    public interface IMissingPersonService
    {
        Task<List<MissingPerson>> GetAllActiveAsync();

        /// <summary>
        /// Trả về danh sách bài đăng đã áp dụng search/filter/sort theo các tham số trong filter.
        /// Cũng tính sẵn TotalCount/SearchingCount/FoundCount cho thanh stats.
        /// </summary>
        Task<MissingPersonListViewModel> GetFilteredAsync(MissingPersonListViewModel filter);

        Task<MissingPerson?> GetByIdAsync(int id);
        Task<MissingPerson> CreateAsync(CreateMissingPersonViewModel model, int userId, string imageUrl);
        Task<bool> DeleteAsync(int id, int userId);
        Task<bool> MarkResolvedAsync(int id, int userId);   // Chức năng 5: đánh dấu đã tìm thấy
    }
}
