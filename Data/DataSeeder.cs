using DaNangSafeMap.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DaNangSafeMap.Data
{
    /// <summary>
    /// Seed dữ liệu giả cho chức năng "Tìm người mất tích".
    /// Chỉ chạy khi bảng missingpersons đang trống nên có thể gọi an toàn ở mỗi lần khởi động app.
    /// </summary>
    public static class DataSeeder
    {
        // Format Description khớp với MissingPersonService.CreateAsync
        private static string BuildDescription(int age, string gender, int? height, string features, string contact, string content)
        {
            var heightStr = height?.ToString() ?? "";
            return $"TUOI:{age}|GIOITINH:{gender}|CHIEUCAO:{heightStr}|DACBIET:{features}|LIENHE:{contact}|NOIDUNG:{content}";
        }

        public static async Task SeedMissingPersonsAsync(ApplicationDbContext db, ILogger logger)
        {
            // Đã có dữ liệu rồi thì bỏ qua, tránh chèn trùng
            if (await db.MissingPersons.AnyAsync())
            {
                logger.LogInformation("[DataSeeder] missingpersons đã có dữ liệu — bỏ qua bước seed.");
                return;
            }

            // Tạo các user mẫu (chỉ tạo nếu email chưa tồn tại).
            // Demo accounts có thể đăng nhập bằng mật khẩu "demo123" (hash BCrypt giống AuthService).
            var demoPasswordHash = BCrypt.Net.BCrypt.HashPassword("demo123");
            var seedUsers = new[]
            {
                new User { FullName = "Nguyễn Thị Lan",  Email = "lan.nguyen@example.com",  Gender = "Nữ",  Address = "123 Nguyễn Văn Linh, Hải Châu, Đà Nẵng",       Role = "User", AuthProvider = "Local", IsActive = true, PasswordHash = demoPasswordHash },
                new User { FullName = "Trần Văn Hùng",   Email = "hung.tran@example.com",   Gender = "Nam", Address = "45 Trần Phú, Hải Châu, Đà Nẵng",               Role = "User", AuthProvider = "Local", IsActive = true, PasswordHash = demoPasswordHash },
                new User { FullName = "Lê Thị Hương",    Email = "huong.le@example.com",    Gender = "Nữ",  Address = "88 Hùng Vương, Thanh Khê, Đà Nẵng",            Role = "User", AuthProvider = "Local", IsActive = true, PasswordHash = demoPasswordHash },
                new User { FullName = "Phạm Quốc Anh",   Email = "anh.pham@example.com",    Gender = "Nam", Address = "12 Lê Duẩn, Hải Châu, Đà Nẵng",                Role = "User", AuthProvider = "Local", IsActive = true, PasswordHash = demoPasswordHash },
                new User { FullName = "Võ Minh Tuấn",    Email = "tuan.vo@example.com",     Gender = "Nam", Address = "7 Nguyễn Tất Thành, Liên Chiểu, Đà Nẵng",      Role = "User", AuthProvider = "Local", IsActive = true, PasswordHash = demoPasswordHash },
            };

            var emailToId = new Dictionary<string, int>();
            foreach (var u in seedUsers)
            {
                var existing = await db.Users.FirstOrDefaultAsync(x => x.Email == u.Email);
                if (existing == null)
                {
                    db.Users.Add(u);
                    await db.SaveChangesAsync();
                    emailToId[u.Email] = u.Id;
                }
                else
                {
                    emailToId[u.Email] = existing.Id;
                }
            }

            // Lấy 1 userId fallback nếu user bị lỗi
            var fallbackUserId = emailToId.Values.FirstOrDefault();
            if (fallbackUserId == 0)
            {
                logger.LogWarning("[DataSeeder] Không tạo được user mẫu — bỏ qua seed missingpersons.");
                return;
            }

            int UserId(string email) => emailToId.TryGetValue(email, out var id) ? id : fallbackUserId;

            // Để null để view hiển thị placeholder "?" thay vì ảnh hỏng
            string? defaultImg = null;
            var now = DateTime.Now;

            var people = new List<MissingPerson>
            {
                new MissingPerson
                {
                    UserId = UserId("lan.nguyen@example.com"),
                    FullName = "Nguyễn Minh Khoa",
                    Description = BuildDescription(8, "Nam", 125,
                        "Áo thun đỏ, quần short xanh, đeo balo Doraemon",
                        "0905 123 456 (mẹ Lan)",
                        "Bé đi tắm biển cùng gia đình tại Mỹ Khê, lúc 16h ngày 20/4 thì không thấy bé đâu nữa. Gia đình đã trình báo công an phường Phước Mỹ."),
                    LastSeenLocation = "Bãi biển Mỹ Khê, phường Phước Mỹ, Sơn Trà, Đà Nẵng",
                    Latitude = 16.06078900m,
                    Longitude = 108.24517400m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddDays(-1)
                },
                new MissingPerson
                {
                    UserId = UserId("hung.tran@example.com"),
                    FullName = "Trần Văn Bảy",
                    Description = BuildDescription(72, "Nam", 165,
                        "Tóc bạc, đeo kính lão, mặc áo sơ mi xám",
                        "0913 222 333 (con trai Hùng)",
                        "Ông bị Alzheimer giai đoạn đầu, sáng nay đi bộ ra khỏi nhà và không trở về. Gia đình rất lo lắng vì ông không nhớ đường về."),
                    LastSeenLocation = "Khu vực chợ Cồn, đường Hùng Vương, Hải Châu, Đà Nẵng",
                    Latitude = 16.06745000m,
                    Longitude = 108.21407300m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddHours(-3)
                },
                new MissingPerson
                {
                    UserId = UserId("huong.le@example.com"),
                    FullName = "Lê Thị Quỳnh Anh",
                    Description = BuildDescription(16, "Nữ", 160,
                        "Đồng phục THPT Phan Châu Trinh, tóc dài cột đuôi gà",
                        "0908 777 888 (mẹ Hương)",
                        "Cháu đi học buổi chiều và chưa về nhà từ tối qua. Điện thoại không liên lạc được. Mong mọi người thấy cháu xin báo gấp."),
                    LastSeenLocation = "Trường THPT Phan Châu Trinh, 167 Lê Lợi, Hải Châu, Đà Nẵng",
                    Latitude = 16.07215000m,
                    Longitude = 108.22119000m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddHours(-18)
                },
                new MissingPerson
                {
                    UserId = UserId("anh.pham@example.com"),
                    FullName = "Nguyễn Hoàng Long",
                    Description = BuildDescription(34, "Nam", 172,
                        "Áo phông trắng, quần jean xanh, đeo balo du lịch màu đen",
                        "0987 654 321",
                        "Anh trai tôi đi phượt một mình lên Bà Nà rồi mất liên lạc. Lần cuối nhắn tin nói đang đi bộ xuống núi nhưng không thấy về."),
                    LastSeenLocation = "Khu du lịch Bà Nà Hills, Hòa Vang, Đà Nẵng",
                    Latitude = 15.99794000m,
                    Longitude = 107.99694000m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddDays(-2)
                },
                new MissingPerson
                {
                    UserId = UserId("tuan.vo@example.com"),
                    FullName = "Võ Thị Mai",
                    Description = BuildDescription(48, "Nữ", 155,
                        "Tóc đen ngắn, mặc áo bà ba màu nâu",
                        "0901 555 666 (em trai Tuấn)",
                        "Chị tôi có tiền sử trầm cảm, đi khỏi nhà sáng 22/4. Cảm ơn mọi người đã chia sẻ — đã tìm thấy chị an toàn tại bến xe trung tâm."),
                    LastSeenLocation = "Bến xe Trung tâm Đà Nẵng, 33 Điện Biên Phủ, Thanh Khê, Đà Nẵng",
                    Latitude = 16.06388000m,
                    Longitude = 108.18928000m,
                    ImageUrl = defaultImg,
                    Status = 2, // Đã tìm thấy
                    CreatedAt = now.AddDays(-5)
                },
                new MissingPerson
                {
                    UserId = UserId("lan.nguyen@example.com"),
                    FullName = "Phạm Hà My",
                    Description = BuildDescription(5, "Nữ", 108,
                        "Váy hồng, kẹp tóc nơ bướm, mất 1 chiếc dép",
                        "0905 123 456",
                        "Cháu đi chơi công viên cùng ông bà, lúc đông người thì lạc nhau. Mọi người ai thấy cháu xin gọi cho gia đình ngay."),
                    LastSeenLocation = "Công viên 29-3, đường Nguyễn Tri Phương, Thanh Khê, Đà Nẵng",
                    Latitude = 16.05996000m,
                    Longitude = 108.20598000m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddHours(-6)
                },
                new MissingPerson
                {
                    UserId = UserId("hung.tran@example.com"),
                    FullName = "Trần Hữu Phúc",
                    Description = BuildDescription(21, "Nam", 175,
                        "Cao gầy, tóc nhuộm vàng, áo hoodie đen",
                        "0913 222 333",
                        "Em trai tôi đang là sinh viên ĐH Bách Khoa, gần đây có dấu hiệu trầm cảm. Đã không về phòng trọ 2 ngày nay."),
                    LastSeenLocation = "Đại học Bách Khoa Đà Nẵng, 54 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng",
                    Latitude = 16.07350000m,
                    Longitude = 108.14982000m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddDays(-2)
                },
                new MissingPerson
                {
                    UserId = UserId("anh.pham@example.com"),
                    FullName = "Đặng Văn Tài",
                    Description = BuildDescription(55, "Nam", 168,
                        "Có sẹo dài bên má trái, đeo đồng hồ Casio đen",
                        "0987 654 321",
                        "Anh ấy là chú họ tôi, bị tai nạn lao động chấn thương đầu, hay đi lung tung. Đã tìm thấy chú tại bệnh viện Đà Nẵng — cảm ơn cộng đồng."),
                    LastSeenLocation = "Bệnh viện Đà Nẵng, 124 Hải Phòng, Hải Châu, Đà Nẵng",
                    Latitude = 16.06734000m,
                    Longitude = 108.21955000m,
                    ImageUrl = defaultImg,
                    Status = 2,
                    CreatedAt = now.AddDays(-10)
                },
                new MissingPerson
                {
                    UserId = UserId("huong.le@example.com"),
                    FullName = "Lê Tuấn Kiệt",
                    Description = BuildDescription(11, "Nam", 140,
                        "Áo thun Spider-Man, quần đen, đi xe đạp màu xanh",
                        "0908 777 888",
                        "Cháu đi chợ giúp mẹ rồi không thấy về. Xe đạp cháu màu xanh, có dán sticker pokemon."),
                    LastSeenLocation = "Chợ Hàn, 119 Trần Phú, Hải Châu, Đà Nẵng",
                    Latitude = 16.07160000m,
                    Longitude = 108.22329000m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddHours(-12)
                },
                new MissingPerson
                {
                    UserId = UserId("tuan.vo@example.com"),
                    FullName = "Hoàng Thị Tâm",
                    Description = BuildDescription(62, "Nữ", 150,
                        "Da rám nắng, tóc búi, mặc áo dài tay xanh đậm",
                        "0901 555 666",
                        "Bà cụ là người vô gia cư hay ngồi ở khu vực cầu Rồng. Mấy hôm nay không ai thấy. Mong cộng đồng giúp tìm để đưa bà về trung tâm bảo trợ."),
                    LastSeenLocation = "Cầu Rồng, đường Bạch Đằng, Hải Châu, Đà Nẵng",
                    Latitude = 16.06112000m,
                    Longitude = 108.22735000m,
                    ImageUrl = defaultImg,
                    Status = 1,
                    CreatedAt = now.AddDays(-4)
                },
            };

            db.MissingPersons.AddRange(people);
            await db.SaveChangesAsync();

            logger.LogInformation("[DataSeeder] Đã chèn {Count} bài đăng missingpersons giả.", people.Count);
            logger.LogInformation("[DataSeeder] 5 demo accounts đã tạo — login bằng mật khẩu 'demo123'. VD: lan.nguyen@example.com, hung.tran@example.com.");
        }
    }
}
