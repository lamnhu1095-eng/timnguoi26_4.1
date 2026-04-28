using DaNangSafeMap.Data;
using DaNangSafeMap.Models.Entities;
using DaNangSafeMap.Models.ViewModels.MissingPerson;
using DaNangSafeMap.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DaNangSafeMap.Services.Implementations
{
    public class MissingPersonService : IMissingPersonService
    {
        private readonly ApplicationDbContext _db;

        public MissingPersonService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Lấy tất cả bài đăng đang active (Status=1) và chưa bị xóa
        public async Task<List<MissingPerson>> GetAllActiveAsync()
        {
            return await _db.MissingPersons
                .Include(m => m.User)
                .Where(m => m.Status != 4 && m.DeletedAt == null)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        // Lấy chi tiết 1 bài
        public async Task<MissingPerson?> GetByIdAsync(int id)
        {
            return await _db.MissingPersons
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.Id == id && m.DeletedAt == null);
        }

        // Tạo bài đăng mới
        public async Task<MissingPerson> CreateAsync(CreateMissingPersonViewModel model, int userId, string imageUrl)
        {
            // Ghép thông tin vào Description theo format: Tuổi|Giới tính|Chiều cao|Đặc điểm|Liên hệ|Nội dung
            var fullDesc = $"TUOI:{model.Age}|GIOITINH:{model.Gender}|CHIEUCAO:{model.Height}|DACBIET:{model.Features}|LIENHE:{model.ContactInfo}|NOIDUNG:{model.Description}";

            var person = new MissingPerson
            {
                UserId = userId,
                FullName = model.FullName,
                Description = fullDesc,
                LastSeenLocation = model.LastSeenLocation,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                ImageUrl = imageUrl,
                Status = 1, // Đang tìm
                CreatedAt = DateTime.Now
            };

            _db.MissingPersons.Add(person);
            await _db.SaveChangesAsync();
            return person;
        }

        // Search + Filter + Sort cho /MissingPerson
        public async Task<MissingPersonListViewModel> GetFilteredAsync(MissingPersonListViewModel f)
        {
            var baseQuery = _db.MissingPersons
                .Include(m => m.User)
                .Where(m => m.Status != 4 && m.DeletedAt == null);

            // Stats luôn tính từ tập active đầy đủ (không phụ thuộc filter)
            var allActive = await baseQuery
                .Select(m => new { m.Status })
                .ToListAsync();
            f.TotalCount = allActive.Count;
            f.SearchingCount = allActive.Count(x => x.Status == 1);
            f.FoundCount = allActive.Count(x => x.Status == 2);

            // ===== Apply filters =====
            var query = baseQuery;

            // 1) Search theo tên hoặc địa điểm
            if (!string.IsNullOrWhiteSpace(f.Q))
            {
                var q = f.Q.Trim();
                query = query.Where(m =>
                    EF.Functions.Like(m.FullName, $"%{q}%") ||
                    EF.Functions.Like(m.LastSeenLocation, $"%{q}%"));
            }

            // 2) Giới tính (lưu trong Description: "GIOITINH:Nam|...")
            if (!string.IsNullOrWhiteSpace(f.Gender))
            {
                var token = $"GIOITINH:{f.Gender}";
                query = query.Where(m => m.Description != null && EF.Functions.Like(m.Description, $"%{token}%"));
            }

            // 3) Khoảng thời gian mất tích (so với CreatedAt)
            var now = DateTime.Now;
            if (f.TimeRange == "h24")
                query = query.Where(m => m.CreatedAt >= now.AddHours(-24));
            else if (f.TimeRange == "h72")
                query = query.Where(m => m.CreatedAt < now.AddHours(-24) && m.CreatedAt >= now.AddHours(-72));
            else if (f.TimeRange == "over72")
                query = query.Where(m => m.CreatedAt < now.AddHours(-72));

            // ===== Materialize trước khi filter trên field text-encoded =====
            var list = await query.ToListAsync();

            // 4) AgeGroup — Tuổi nằm trong Description "TUOI:N|..." nên parse ở memory
            if (!string.IsNullOrWhiteSpace(f.AgeGroup))
            {
                list = list.Where(m =>
                {
                    var age = ParseAge(m.Description);
                    if (age == null) return false;
                    return f.AgeGroup switch
                    {
                        "child"  => age <= 12,
                        "teen"   => age >= 13 && age <= 17,
                        "adult"  => age >= 18 && age <= 59,
                        "senior" => age >= 60,
                        _        => true
                    };
                }).ToList();
            }

            // ===== Sort =====
            list = (f.Sort ?? "newest") switch
            {
                "near" when f.UserLat.HasValue && f.UserLng.HasValue =>
                    list
                        .OrderBy(m => m.Latitude.HasValue && m.Longitude.HasValue
                            ? Haversine(f.UserLat.Value, f.UserLng.Value, (double)m.Latitude.Value, (double)m.Longitude.Value)
                            : double.MaxValue)
                        .ThenByDescending(m => m.CreatedAt)
                        .ToList(),

                // "Sắp đủ 72h": chỉ Status=1 (đang tìm) ưu tiên ở trên, sort theo CreatedAt ASC
                // (cũ nhất = gần / đã quá mốc 72h, cần action gấp).
                "urgent" =>
                    list
                        .OrderBy(m => m.Status == 1 ? 0 : 1)
                        .ThenBy(m => m.CreatedAt)
                        .ToList(),

                _ /* newest */ =>
                    list.OrderByDescending(m => m.CreatedAt).ToList()
            };

            f.Items = list;
            return f;
        }

        private static int? ParseAge(string? description)
        {
            if (string.IsNullOrEmpty(description)) return null;
            foreach (var part in description.Split('|'))
            {
                if (part.StartsWith("TUOI:") && int.TryParse(part.Substring(5), out var n))
                    return n;
            }
            return null;
        }

        // Khoảng cách Haversine (km) giữa 2 điểm lat/lng
        private static double Haversine(double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6371.0;
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLng = (lng2 - lng1) * Math.PI / 180.0;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                       Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        // Xóa bài (soft delete)
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var person = await _db.MissingPersons.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
            if (person == null) return false;

            person.DeletedAt = DateTime.Now;
            person.Status = 4; // Deleted
            await _db.SaveChangesAsync();
            return true;
        }

        // Đánh dấu đã tìm thấy — chỉ owner mới làm được
        public async Task<bool> MarkResolvedAsync(int id, int userId)
        {
            var person = await _db.MissingPersons.FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
            if (person == null) return false;

            person.Status = 2; // Resolved
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
