using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Suphitchaya_0301_L3.Models;

public static class DbInitializer
{
    public static void Initialize(Csi402dbContext context)
    {
        context.Database.EnsureCreated();

        // Drop promotions table if still exists in database
        try { context.Database.ExecuteSqlRaw("DROP TABLE IF EXISTS promotions;"); } catch { }

        // 1. Seed & Ensure Users for all Roles exist
        var defaultUsers = new List<User>
        {
            new User
            {
                Username = "admin",
                FullName = "ผู้ดูแลระบบ (System Administrator)",
                Email = "admin@grandhorizon.com",
                Password = "123456",
                Role = "Admin",
                Department = "IT & System Administration",
                Phone = "081-111-2222",
                Status = "Active",
                MembershipTier = "Platinum",
                RewardPoints = 5000,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "executive",
                FullName = "คุณพิธาน พิริยะกุล (Executive Director / เจ้าของกิจการ)",
                Email = "executive@grandhorizon.com",
                Password = "123456",
                Role = "Executive",
                Department = "Executive Board",
                Phone = "081-000-9999",
                Status = "Active",
                MembershipTier = "Platinum",
                RewardPoints = 10000,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "manager",
                FullName = "คุณสมชาย ใจดี (Hotel Manager / ผู้จัดการโรงแรม)",
                Email = "manager@grandhorizon.com",
                Password = "123456",
                Role = "Manager",
                Department = "Management",
                Phone = "081-999-8888",
                Status = "Active",
                MembershipTier = "Gold",
                RewardPoints = 2800,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "somchai",
                FullName = "คุณสมชาย ใจดี",
                Email = "somchai@example.com",
                Password = "123456",
                Role = "Manager",
                Department = "Management",
                Phone = "081-999-8888",
                Status = "Active",
                MembershipTier = "Gold",
                RewardPoints = 2800,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "frontdesk",
                FullName = "คุณวิไล สุขสำราญ (Front Desk Officer / พนักงานต้อนรับ)",
                Email = "frontdesk@grandhorizon.com",
                Password = "123456",
                Role = "FrontDesk",
                Department = "Front Office",
                Phone = "082-333-4444",
                Status = "Active",
                MembershipTier = "Silver",
                RewardPoints = 1500,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "wilai",
                FullName = "คุณวิไล สุขสำราญ",
                Email = "wilai@example.com",
                Password = "123456",
                Role = "FrontDesk",
                Department = "Front Office",
                Phone = "082-XXX-XXXX",
                Status = "Active",
                MembershipTier = "Silver",
                RewardPoints = 500,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "housekeeping",
                FullName = "คุณสุดา ปัดกวาด (Head Housekeeper / หัวหน้าแม่บ้าน)",
                Email = "housekeeping@grandhorizon.com",
                Password = "123456",
                Role = "Housekeeping",
                Department = "Housekeeping",
                Phone = "083-444-5555",
                Status = "Active",
                MembershipTier = "Silver",
                RewardPoints = 800,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "finance",
                FullName = "เจ้าหน้าที่ฝ่ายการเงิน (Finance Officer)",
                Email = "finance@grandhorizon.com",
                Password = "123456",
                Role = "Finance",
                Department = "Accounting & Finance",
                Phone = "085-555-4321",
                Status = "Active",
                MembershipTier = "Gold",
                RewardPoints = 1000,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "member",
                FullName = "คุณสุพิชฌาย์ สุขใจ (Member / สมาชิก)",
                Email = "member@example.com",
                Password = "123456",
                Role = "Member",
                Department = "Customer",
                Phone = "089-123-4567",
                Status = "Active",
                MembershipTier = "Silver",
                RewardPoints = 1250,
                CreatedAt = DateTime.UtcNow
            }
        };

        foreach (var u in defaultUsers)
        {
            if (!context.Users.Any(existing => existing.Email.ToLower() == u.Email.ToLower()))
            {
                context.Users.Add(u);
            }
        }
        context.SaveChanges();

        // 2. Seed RoomTypes
        if (!context.RoomTypes.Any())
        {
            var roomTypes = new List<RoomType>
            {
                new RoomType
                {
                    Name = "Deluxe Ocean View",
                    Description = "ห้องพักวิวทะเล ตกแต่งสไตล์โมเดิร์น เหมาะสำหรับผู้เข้าพักที่ต้องการความสะดวกสบายและบรรยากาศอันผ่อนคลาย",
                    BasePrice = 2800.00m,
                    Size = "35 ตารางเมตร",
                    BedType = "King Size Bed",
                    MaxGuests = 3,
                    ViewType = "Sea View",
                    TotalRooms = 18,
                    ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=1200",
                    Status = "เปิดขาย",
                    CreatedAt = DateTime.UtcNow
                },
                new RoomType
                {
                    Name = "Superior Suite",
                    Description = "ห้องพักชุดพิเศษ หรูหรากว้างขวาง พร้อมห้องนั่งเล่นและระเบียงชมวิวทะเล",
                    BasePrice = 4500.00m,
                    Size = "50 ตารางเมตร",
                    BedType = "1 King Bed + 1 Single Bed",
                    MaxGuests = 4,
                    ViewType = "Sea View",
                    TotalRooms = 10,
                    ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=1200",
                    Status = "เปิดขาย",
                    CreatedAt = DateTime.UtcNow
                },
                new RoomType
                {
                    Name = "Superior Garden",
                    Description = "ห้องพักวิวสวนร่มรื่น เงียบสงบใกล้ชิดธรรมชาติ เหมาะแก่การพักผ่อนอย่างแท้จริง",
                    BasePrice = 2200.00m,
                    Size = "32 ตารางเมตร",
                    BedType = "Queen Size Bed",
                    MaxGuests = 2,
                    ViewType = "Garden View",
                    TotalRooms = 9,
                    ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=1200",
                    Status = "เปิดขาย",
                    CreatedAt = DateTime.UtcNow
                },
                new RoomType
                {
                    Name = "Family Room",
                    Description = "ห้องพักสำหรับครอบครัว พื้นที่กว้างขวาง เหมาะสำหรับการเข้าพักพร้อมครอบครัวและเด็กๆ",
                    BasePrice = 4200.00m,
                    Size = "50 ตารางเมตร",
                    BedType = "1 King Bed + 2 Single Beds",
                    MaxGuests = 4,
                    ViewType = "Garden View",
                    TotalRooms = 8,
                    ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=1200",
                    Status = "เปิดขาย",
                    CreatedAt = DateTime.UtcNow
                },
                new RoomType
                {
                    Name = "Grand Horizon Suite",
                    Description = "ห้องพัก Suite ระดับพรีเมียม มีพื้นที่นั่งเล่นแยกเป็นสัดส่วน พร้อมวิวพาโนรามาและสิ่งอำนวยความสะดวกครบครัน",
                    BasePrice = 6500.00m,
                    Size = "85 ตารางเมตร",
                    BedType = "2 King Size Beds",
                    MaxGuests = 6,
                    ViewType = "Panoramic View",
                    TotalRooms = 5,
                    ImageUrl = "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=1200",
                    Status = "เปิดขาย",
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.RoomTypes.AddRange(roomTypes);
            context.SaveChanges();
        }

        // 3. Seed Rooms (50 ห้อง)
        if (!context.Rooms.Any() || context.Rooms.Count() < 50)
        {
            var deluxeType = context.RoomTypes.FirstOrDefault(r => r.Name == "Deluxe Ocean View");
            var suiteType = context.RoomTypes.FirstOrDefault(r => r.Name == "Superior Suite");
            var gardenType = context.RoomTypes.FirstOrDefault(r => r.Name == "Superior Garden");
            var familyType = context.RoomTypes.FirstOrDefault(r => r.Name == "Family Room");
            var grandType = context.RoomTypes.FirstOrDefault(r => r.Name == "Grand Horizon Suite");

            if (deluxeType != null && suiteType != null && gardenType != null && familyType != null && grandType != null)
            {
            var existingRoomNumbers = context.Rooms.Select(r => r.RoomNumber).ToHashSet();

            var all50Rooms = new List<Room>
            {
                // Floor 1 (10 ห้อง: 101 - 110)
                new Room { RoomNumber = "101", Floor = 1, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "102", Floor = 1, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "103", Floor = 1, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "104", Floor = 1, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "ทำความสะอาด" },
                new Room { RoomNumber = "105", Floor = 1, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "106", Floor = 1, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "107", Floor = 1, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "108", Floor = 1, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "109", Floor = 1, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "110", Floor = 1, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "ปิดปรับปรุง" },

                // Floor 2 (10 ห้อง: 201 - 210)
                new Room { RoomNumber = "201", Floor = 2, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "202", Floor = 2, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "203", Floor = 2, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "204", Floor = 2, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "205", Floor = 2, RoomTypeId = gardenType.Id, PricePerNight = 2200.00m, Status = "ทำความสะอาด" },
                new Room { RoomNumber = "206", Floor = 2, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "207", Floor = 2, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "208", Floor = 2, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "209", Floor = 2, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "210", Floor = 2, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },

                // Floor 3 (10 ห้อง: 301 - 310)
                new Room { RoomNumber = "301", Floor = 3, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "302", Floor = 3, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "ทำความสะอาด" },
                new Room { RoomNumber = "303", Floor = 3, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "304", Floor = 3, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "305", Floor = 3, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "306", Floor = 3, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "307", Floor = 3, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "308", Floor = 3, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "309", Floor = 3, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "ทำความสะอาด" },
                new Room { RoomNumber = "310", Floor = 3, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },

                // Floor 4 (10 ห้อง: 401 - 410)
                new Room { RoomNumber = "401", Floor = 4, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "402", Floor = 4, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "403", Floor = 4, RoomTypeId = deluxeType.Id, PricePerNight = 2800.00m, Status = "ปิดปรับปรุง" },
                new Room { RoomNumber = "404", Floor = 4, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "405", Floor = 4, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "406", Floor = 4, RoomTypeId = familyType.Id, PricePerNight = 4200.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "407", Floor = 4, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "408", Floor = 4, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "409", Floor = 4, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "410", Floor = 4, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "พร้อมใช้งาน" },

                // Floor 5 (10 ห้อง: 501 - 510)
                new Room { RoomNumber = "501", Floor = 5, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "502", Floor = 5, RoomTypeId = grandType.Id, PricePerNight = 6500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "503", Floor = 5, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "504", Floor = 5, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "505", Floor = 5, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "ทำความสะอาด" },
                new Room { RoomNumber = "506", Floor = 5, RoomTypeId = suiteType.Id, PricePerNight = 4500.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "507", Floor = 5, RoomTypeId = grandType.Id, PricePerNight = 6500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "508", Floor = 5, RoomTypeId = grandType.Id, PricePerNight = 6500.00m, Status = "พร้อมใช้งาน" },
                new Room { RoomNumber = "509", Floor = 5, RoomTypeId = grandType.Id, PricePerNight = 6500.00m, Status = "ไม่ว่าง (มีผู้เข้าพัก)" },
                new Room { RoomNumber = "510", Floor = 5, RoomTypeId = grandType.Id, PricePerNight = 6500.00m, Status = "พร้อมใช้งาน" }
            };

            var roomsToAdd = all50Rooms.Where(r => !existingRoomNumbers.Contains(r.RoomNumber)).ToList();
            if (roomsToAdd.Any())
            {
                context.Rooms.AddRange(roomsToAdd);
                context.SaveChanges();
            }

            // ซิงค์จำนวนห้อง (TotalRooms) ในตาราง room_types ให้ตรงกับความเป็นจริง
            deluxeType.TotalRooms = context.Rooms.Count(r => r.RoomTypeId == deluxeType.Id);
            suiteType.TotalRooms = context.Rooms.Count(r => r.RoomTypeId == suiteType.Id);
            gardenType.TotalRooms = context.Rooms.Count(r => r.RoomTypeId == gardenType.Id);
            familyType.TotalRooms = context.Rooms.Count(r => r.RoomTypeId == familyType.Id);
            grandType.TotalRooms = context.Rooms.Count(r => r.RoomTypeId == grandType.Id);
            context.SaveChanges();
        }
    }

        // 4. Seed Bookings
        if (!context.Bookings.Any())
        {
            var userMember = context.Users.FirstOrDefault(u => u.Email == "member@example.com");
            var userSomchai = context.Users.FirstOrDefault(u => u.Email == "somchai@example.com");
            var userWilai = context.Users.FirstOrDefault(u => u.Email == "wilai@example.com");

            var deluxeType = context.RoomTypes.FirstOrDefault(r => r.Name == "Deluxe Ocean View");
            var suiteType = context.RoomTypes.FirstOrDefault(r => r.Name == "Superior Suite");
            var grandType = context.RoomTypes.FirstOrDefault(r => r.Name == "Grand Horizon Suite");

            var room302 = context.Rooms.FirstOrDefault(r => r.RoomNumber == "302");
            var room501 = context.Rooms.FirstOrDefault(r => r.RoomNumber == "501");
            var room502 = context.Rooms.FirstOrDefault(r => r.RoomNumber == "502");

            if (deluxeType != null && suiteType != null && grandType != null)
            {
                var bookings = new List<Booking>
                {
                    new Booking
                    {
                        BookingCode = "#BK-8492",
                        UserId = userSomchai?.Id,
                        RoomId = room302?.Id,
                        RoomTypeId = deluxeType.Id,
                        GuestName = "คุณสมชาย ใจดี",
                        GuestEmail = "somchai@example.com",
                        GuestPhone = "081-999-8888",
                        CheckInDate = DateTime.UtcNow.Date.AddDays(1),
                        CheckOutDate = DateTime.UtcNow.Date.AddDays(3),
                        NumberOfNights = 2,
                        NumberOfGuests = 2,
                        BreakfastIncluded = true,
                        TotalAmount = 5600.00m,
                        Status = "ยืนยันแล้ว",
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new Booking
                    {
                        BookingCode = "#BK-8493",
                        UserId = userWilai?.Id,
                        RoomId = room501?.Id,
                        RoomTypeId = suiteType.Id,
                        GuestName = "คุณวิไล สุขสำราญ",
                        GuestEmail = "wilai@example.com",
                        GuestPhone = "082-XXX-XXXX",
                        CheckInDate = DateTime.UtcNow.Date.AddDays(5),
                        CheckOutDate = DateTime.UtcNow.Date.AddDays(8),
                        NumberOfNights = 3,
                        NumberOfGuests = 3,
                        BreakfastIncluded = false,
                        TotalAmount = 12000.00m,
                        Status = "รอชำระเงิน",
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    },
                    new Booking
                    {
                        BookingCode = "#GH-2026-8901",
                        UserId = userMember?.Id,
                        RoomId = room302?.Id,
                        RoomTypeId = deluxeType.Id,
                        GuestName = "คุณสุพิชฌาย์",
                        GuestEmail = "member@example.com",
                        GuestPhone = "089-123-4567",
                        CheckInDate = DateTime.UtcNow.Date.AddDays(10),
                        CheckOutDate = DateTime.UtcNow.Date.AddDays(12),
                        NumberOfNights = 2,
                        NumberOfGuests = 2,
                        BreakfastIncluded = true,
                        TotalAmount = 6500.00m,
                        Status = "ยืนยันแล้ว",
                        CreatedAt = DateTime.UtcNow.AddDays(-3)
                    },
                    new Booking
                    {
                        BookingCode = "#GH-2026-1120",
                        UserId = userMember?.Id,
                        RoomId = room502?.Id,
                        RoomTypeId = grandType.Id,
                        GuestName = "คุณสุพิชฌาย์",
                        GuestEmail = "member@example.com",
                        GuestPhone = "089-123-4567",
                        CheckInDate = DateTime.UtcNow.Date.AddDays(-15),
                        CheckOutDate = DateTime.UtcNow.Date.AddDays(-14),
                        NumberOfNights = 1,
                        NumberOfGuests = 2,
                        BreakfastIncluded = true,
                        TotalAmount = 4200.00m,
                        Status = "เข้าพักเรียบร้อยแล้ว",
                        CreatedAt = DateTime.UtcNow.AddDays(-20)
                    }
                };
                context.Bookings.AddRange(bookings);
                context.SaveChanges();
            }
        }

        // 5. Seed Payments
        if (!context.Payments.Any())
        {
            var booking8492 = context.Bookings.FirstOrDefault(b => b.BookingCode == "#BK-8492");
            var booking8901 = context.Bookings.FirstOrDefault(b => b.BookingCode == "#GH-2026-8901");
            var adminUser = context.Users.FirstOrDefault(u => u.Role == "Admin");

            if (booking8492 != null)
            {
                context.Payments.Add(new Payment
                {
                    PaymentCode = "#PAY-301",
                    BookingId = booking8492.Id,
                    PayerName = "คุณสมชาย ใจดี",
                    Amount = 5600.00m,
                    PaymentMethod = "Bank Transfer",
                    SlipImageUrl = "/images/sample-slip.png",
                    Status = "รอตรวจสอบ",
                    PaymentDate = DateTime.UtcNow.AddDays(-1)
                });
            }

            if (booking8901 != null)
            {
                context.Payments.Add(new Payment
                {
                    PaymentCode = "#PAY-302",
                    BookingId = booking8901.Id,
                    PayerName = "คุณสุพิชฌาย์",
                    Amount = 6500.00m,
                    PaymentMethod = "Credit Card",
                    SlipImageUrl = null,
                    Status = "อนุมัติ",
                    PaymentDate = DateTime.UtcNow.AddDays(-3),
                    ApprovedAt = DateTime.UtcNow.AddDays(-3),
                    ApprovedByUserId = adminUser?.Id,
                    Notes = "Payment verified via Credit Card Gateway"
                });
            }

            context.SaveChanges();
        }

        // 6. Seed MonthlyReports
        if (!context.MonthlyReports.Any())
        {
            var reports = new List<MonthlyReport>
            {
                new MonthlyReport
                {
                    Year = 2026,
                    Month = 5,
                    MonthName = "พฤษภาคม 2026",
                    TotalBookings = 18,
                    TotalRevenue = 68200.00m,
                    AverageOccupancyRate = 65.20m,
                    Status = "ปิดรอบแล้ว",
                    CreatedAt = DateTime.UtcNow.AddMonths(-1)
                },
                new MonthlyReport
                {
                    Year = 2026,
                    Month = 6,
                    MonthName = "มิถุนายน 2026",
                    TotalBookings = 24,
                    TotalRevenue = 95400.00m,
                    AverageOccupancyRate = 78.50m,
                    Status = "ปิดรอบแล้ว",
                    CreatedAt = DateTime.UtcNow
                },
                new MonthlyReport
                {
                    Year = 2026,
                    Month = 7,
                    MonthName = "กรกฎาคม 2026",
                    TotalBookings = 34,
                    TotalRevenue = 128500.00m,
                    AverageOccupancyRate = 82.00m,
                    Status = "กำลังดำเนินการ",
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.MonthlyReports.AddRange(reports);
            context.SaveChanges();
        }
    }
}
