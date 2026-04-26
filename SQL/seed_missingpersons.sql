-- =====================================================================
-- Dữ liệu giả (seed) cho chức năng "Tìm người mất tích"
-- =====================================================================
-- Cách dùng:
--   mysql -u root -p DaNangSafeMap < SQL/seed_missingpersons.sql
--
-- File này chèn:
--   1. Một số user mẫu (đăng bài tìm người)
--   2. 10 bài đăng missingpersons với đa dạng trạng thái, giới tính, tuổi
--
-- Format Description khớp với MissingPersonService.CreateAsync:
--   TUOI:{Age}|GIOITINH:{Gender}|CHIEUCAO:{Height}|DACBIET:{Features}|LIENHE:{ContactInfo}|NOIDUNG:{Content}
-- =====================================================================

-- ---- Users mẫu (chỉ chèn nếu chưa tồn tại) -------------------------------
INSERT IGNORE INTO `users`
    (`FullName`, `Gender`, `Address`, `Email`, `PasswordHash`, `AuthProvider`, `Role`, `IsActive`, `CreatedAt`)
VALUES
    ('Nguyễn Thị Lan',  'Nữ',  '123 Nguyễn Văn Linh, Hải Châu, Đà Nẵng',  'lan.nguyen@example.com',   '$2a$11$seedhashplaceholderxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'Local', 'User', 1, NOW()),
    ('Trần Văn Hùng',   'Nam', '45 Trần Phú, Hải Châu, Đà Nẵng',          'hung.tran@example.com',    '$2a$11$seedhashplaceholderxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'Local', 'User', 1, NOW()),
    ('Lê Thị Hương',    'Nữ',  '88 Hùng Vương, Thanh Khê, Đà Nẵng',       'huong.le@example.com',     '$2a$11$seedhashplaceholderxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'Local', 'User', 1, NOW()),
    ('Phạm Quốc Anh',   'Nam', '12 Lê Duẩn, Hải Châu, Đà Nẵng',           'anh.pham@example.com',     '$2a$11$seedhashplaceholderxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'Local', 'User', 1, NOW()),
    ('Võ Minh Tuấn',    'Nam', '7 Nguyễn Tất Thành, Liên Chiểu, Đà Nẵng', 'tuan.vo@example.com',      '$2a$11$seedhashplaceholderxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx', 'Local', 'User', 1, NOW());

-- ---- Bài đăng tìm người mất tích ----------------------------------------
INSERT INTO `missingpersons`
    (`UserId`, `FullName`, `Description`, `LastSeenLocation`, `Latitude`, `Longitude`, `ImageUrl`, `Status`, `CreatedAt`)
VALUES
    -- 1. Trẻ em đi lạc tại biển Mỹ Khê
    ((SELECT Id FROM users WHERE Email='lan.nguyen@example.com'),
     'Nguyễn Minh Khoa',
     'TUOI:8|GIOITINH:Nam|CHIEUCAO:125|DACBIET:Áo thun đỏ, quần short xanh, đeo balo Doraemon|LIENHE:0905 123 456 (mẹ Lan)|NOIDUNG:Bé đi tắm biển cùng gia đình tại Mỹ Khê, lúc 16h ngày 20/4 thì không thấy bé đâu nữa. Gia đình đã trình báo công an phường Phước Mỹ.',
     'Bãi biển Mỹ Khê, phường Phước Mỹ, Sơn Trà, Đà Nẵng',
     16.06078900, 108.24517400,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 1 DAY)),

    -- 2. Người cao tuổi mất trí nhớ
    ((SELECT Id FROM users WHERE Email='hung.tran@example.com'),
     'Trần Văn Bảy',
     'TUOI:72|GIOITINH:Nam|CHIEUCAO:165|DACBIET:Tóc bạc, đeo kính lão, mặc áo sơ mi xám|LIENHE:0913 222 333 (con trai Hùng)|NOIDUNG:Ông bị Alzheimer giai đoạn đầu, sáng nay đi bộ ra khỏi nhà và không trở về. Gia đình rất lo lắng vì ông không nhớ đường về.',
     'Khu vực chợ Cồn, đường Hùng Vương, Hải Châu, Đà Nẵng',
     16.06745000, 108.21407300,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 3 HOUR)),

    -- 3. Học sinh trung học không về nhà
    ((SELECT Id FROM users WHERE Email='huong.le@example.com'),
     'Lê Thị Quỳnh Anh',
     'TUOI:16|GIOITINH:Nữ|CHIEUCAO:160|DACBIET:Đồng phục THPT Phan Châu Trinh, tóc dài cột đuôi gà|LIENHE:0908 777 888 (mẹ Hương)|NOIDUNG:Cháu đi học buổi chiều và chưa về nhà từ tối qua. Điện thoại không liên lạc được. Mong mọi người thấy cháu xin báo gấp.',
     'Trường THPT Phan Châu Trinh, 167 Lê Lợi, Hải Châu, Đà Nẵng',
     16.07215000, 108.22119000,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 18 HOUR)),

    -- 4. Du khách nước ngoài đi lạc
    ((SELECT Id FROM users WHERE Email='anh.pham@example.com'),
     'Nguyễn Hoàng Long',
     'TUOI:34|GIOITINH:Nam|CHIEUCAO:172|DACBIET:Áo phông trắng, quần jean xanh, đeo balo du lịch màu đen|LIENHE:0987 654 321|NOIDUNG:Anh trai tôi đi phượt một mình lên Bà Nà rồi mất liên lạc. Lần cuối nhắn tin nói đang đi bộ xuống núi nhưng không thấy về.',
     'Khu du lịch Bà Nà Hills, Hòa Vang, Đà Nẵng',
     15.99794000, 107.99694000,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 2 DAY)),

    -- 5. Phụ nữ trung niên tâm thần (đã tìm thấy)
    ((SELECT Id FROM users WHERE Email='tuan.vo@example.com'),
     'Võ Thị Mai',
     'TUOI:48|GIOITINH:Nữ|CHIEUCAO:155|DACBIET:Tóc đen ngắn, mặc áo bà ba màu nâu|LIENHE:0901 555 666 (em trai Tuấn)|NOIDUNG:Chị tôi có tiền sử trầm cảm, đi khỏi nhà sáng 22/4. Cảm ơn mọi người đã chia sẻ — đã tìm thấy chị an toàn tại bến xe trung tâm.',
     'Bến xe Trung tâm Đà Nẵng, 33 Điện Biên Phủ, Thanh Khê, Đà Nẵng',
     16.06388000, 108.18928000,
     NULL, 2, DATE_SUB(NOW(), INTERVAL 5 DAY)),

    -- 6. Bé gái 5 tuổi đi lạc tại công viên
    ((SELECT Id FROM users WHERE Email='lan.nguyen@example.com'),
     'Phạm Hà My',
     'TUOI:5|GIOITINH:Nữ|CHIEUCAO:108|DACBIET:Váy hồng, kẹp tóc nơ bướm, mất 1 chiếc dép|LIENHE:0905 123 456|NOIDUNG:Cháu đi chơi công viên cùng ông bà, lúc đông người thì lạc nhau. Mọi người ai thấy cháu xin gọi cho gia đình ngay.',
     'Công viên 29-3, đường Nguyễn Tri Phương, Thanh Khê, Đà Nẵng',
     16.05996000, 108.20598000,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 6 HOUR)),

    -- 7. Sinh viên trầm cảm
    ((SELECT Id FROM users WHERE Email='hung.tran@example.com'),
     'Trần Hữu Phúc',
     'TUOI:21|GIOITINH:Nam|CHIEUCAO:175|DACBIET:Cao gầy, tóc nhuộm vàng, áo hoodie đen|LIENHE:0913 222 333|NOIDUNG:Em trai tôi đang là sinh viên ĐH Bách Khoa, gần đây có dấu hiệu trầm cảm. Đã không về phòng trọ 2 ngày nay.',
     'Đại học Bách Khoa Đà Nẵng, 54 Nguyễn Lương Bằng, Liên Chiểu, Đà Nẵng',
     16.07350000, 108.14982000,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 2 DAY)),

    -- 8. Người đàn ông trung niên (đã tìm thấy)
    ((SELECT Id FROM users WHERE Email='anh.pham@example.com'),
     'Đặng Văn Tài',
     'TUOI:55|GIOITINH:Nam|CHIEUCAO:168|DACBIET:Có sẹo dài bên má trái, đeo đồng hồ Casio đen|LIENHE:0987 654 321|NOIDUNG:Anh ấy là chú họ tôi, bị tai nạn lao động chấn thương đầu, hay đi lung tung. Đã tìm thấy chú tại bệnh viện Đà Nẵng — cảm ơn cộng đồng.',
     'Bệnh viện Đà Nẵng, 124 Hải Phòng, Hải Châu, Đà Nẵng',
     16.06734000, 108.21955000,
     NULL, 2, DATE_SUB(NOW(), INTERVAL 10 DAY)),

    -- 9. Trẻ em mất tích tại chợ
    ((SELECT Id FROM users WHERE Email='huong.le@example.com'),
     'Lê Tuấn Kiệt',
     'TUOI:11|GIOITINH:Nam|CHIEUCAO:140|DACBIET:Áo thun Spider-Man, quần đen, đi xe đạp màu xanh|LIENHE:0908 777 888|NOIDUNG:Cháu đi chợ giúp mẹ rồi không thấy về. Xe đạp cháu màu xanh, có dán sticker pokemon.',
     'Chợ Hàn, 119 Trần Phú, Hải Châu, Đà Nẵng',
     16.07160000, 108.22329000,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 12 HOUR)),

    -- 10. Người vô gia cư
    ((SELECT Id FROM users WHERE Email='tuan.vo@example.com'),
     'Hoàng Thị Tâm',
     'TUOI:62|GIOITINH:Nữ|CHIEUCAO:150|DACBIET:Da rám nắng, tóc búi, mặc áo dài tay xanh đậm|LIENHE:0901 555 666|NOIDUNG:Bà cụ là người vô gia cư hay ngồi ở khu vực cầu Rồng. Mấy hôm nay không ai thấy. Mong cộng đồng giúp tìm để đưa bà về trung tâm bảo trợ.',
     'Cầu Rồng, đường Bạch Đằng, Hải Châu, Đà Nẵng',
     16.06112000, 108.22735000,
     NULL, 1, DATE_SUB(NOW(), INTERVAL 4 DAY));
