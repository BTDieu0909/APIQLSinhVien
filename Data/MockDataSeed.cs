using System;
using System.Linq;
using System.Collections.Generic;
using Bogus;
using APIQLSinhVien.Data;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Data
{
    public static class MockDataSeeder
    {
        public static void Seed(QLSVDBContext context)
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            SeedKhoas(context);
            SeedPhanQuyens(context);
            SeedTaiKhoans(context);
            SeedSinhViens(context);
            SeedGiangViens(context);
            SeedHocKys(context);
            SeedHocPhans(context);
            SeedLopHocPhans(context);
            SeedKetQuaHocTaps(context);
        }

        private static void SeedKhoas(QLSVDBContext context)
        {
            var faker = new Faker<Khoa>()
                .RuleFor(k => k.Makhoa, f => f.Random.AlphaNumeric(5).ToUpper())
                .RuleFor(k => k.TenKhoa, f => f.Commerce.Department())
                .RuleFor(k => k.Mota, f => f.Lorem.Sentence())
                .RuleFor(k => k.NgayThanhLap, f => f.Date.Past(20).Date) 
                .RuleFor(k => k.NgayKetThuc, f => f.Random.Bool(0.2f) 
                                                 ? f.Date.Past(1, DateTime.UtcNow).Date
                                                 : (DateTime?)null)
                .RuleFor(k => k.TrangThai, f => true);

            var items = faker.Generate(5);
            context.Khoas.AddRange(items);
            context.SaveChanges();
        }


        private static void SeedPhanQuyens(QLSVDBContext context)
        {
            context.SaveChanges();
        }

        private static void SeedTaiKhoans(QLSVDBContext context)
        {
            var quuyens = context.PhanQuyens.ToList();
            var used = new HashSet<string>();

            var faker = new Faker<TaiKhoan>()
                .RuleFor(t => t.TenDangNhap, f => {
                    string u;
                    do { u = f.Internet.UserName().ToLower(); }
                    while (!used.Add(u));
                    return u;
                })
                .RuleFor(t => t.MatKhau, f => BCrypt.Net.BCrypt.HashPassword(f.Internet.Password(8), 12))
                .RuleFor(t => t.IdPhanQuyen, f => f.PickRandom(quuyens).Id)
                .RuleFor(t => t.TrangThai, true)
                .RuleFor(t => t.NgayTao, f => f.Date.Past(1).ToUniversalTime())
                .RuleFor(t => t.NgayHetHan, (f, t) =>
                    f.Random.Bool(0.3f) ? t.NgayTao.AddMonths(f.Random.Int(6, 24)) : null);

            var items = faker.Generate(20);
            context.TaiKhoans.AddRange(items);
            context.SaveChanges();
        }


        private static void SeedSinhViens(QLSVDBContext context)
        {
            var khoas = context.Khoas.AsNoTracking().ToList();

            var usedForSV = context.SinhViens
                .Select(sv => sv.TenDangNhap)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var allAcc = context.TaiKhoans
                .Where(t => t.IdPhanQuyen == 3 && !usedForSV.Contains(t.TenDangNhap))
                .Select(t => new { t.TenDangNhap, t.NgayTao, t.NgayHetHan })
                .ToList();

            var usedPick = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var faker = new Faker<SinhVien>()
                .RuleFor(s => s.TenDangNhap, f =>
                {
                    string uname;
                    do
                    {
                        uname = f.PickRandom(allAcc).TenDangNhap;
                    } while (!usedPick.Add(uname));
                    return uname;
                })
                .RuleFor(s => s.HoTen, f => f.Name.FullName())
                .RuleFor(s => s.NgaySinh, f => f.Date.Past(23, DateTime.UtcNow.AddYears(-18)).Date)
                .RuleFor(s => s.GioiTinh, f => f.Random.Bool())
                .RuleFor(s => s.Lop, f => $"D21CNTT{f.Random.Number(1, 4):00}")
                .RuleFor(s => s.MaKhoa, f => f.PickRandom(khoas).Makhoa)
                .RuleFor(s => s.NgayBatDauHoc, (f, sv) =>
                {
                    return allAcc.First(a => a.TenDangNhap == sv.TenDangNhap).NgayTao.Date;
                })
                .RuleFor(s => s.NgayKetThucHoc, (f, sv) =>
                {
                    return allAcc.First(a => a.TenDangNhap == sv.TenDangNhap).NgayHetHan?.Date;
                })
                .RuleFor(s => s.TrangThai, f => true);

            var count = Math.Min(10, allAcc.Count);
            var items = faker.Generate(count);

            context.SinhViens.AddRange(items);
            context.SaveChanges();
        }

        private static void SeedGiangViens(QLSVDBContext context)
        {
            var khoas = context.Khoas.AsNoTracking().ToList();
            var usedForGV = context.GiangViens
                .Select(gv => gv.TenDangNhap)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var allAcc = context.TaiKhoans
                .Where(t => t.IdPhanQuyen == 2 && !usedForGV.Contains(t.TenDangNhap))
                .Select(t => new { t.TenDangNhap, t.NgayTao, t.NgayHetHan })
                .ToList();

            var usedPick = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var faker = new Faker<GiangVien>()
                .RuleFor(g => g.TenDangNhap, f =>
                {
                    string uname;
                    do
                    {
                        uname = f.PickRandom(allAcc).TenDangNhap;
                    } while (!usedPick.Add(uname));
                    return uname;
                })
                .RuleFor(g => g.HoTen, f => f.Name.FullName())
                .RuleFor(g => g.Bomon, f => f.Commerce.Department())
                .RuleFor(g => g.MaKhoa, f => f.PickRandom(khoas).Makhoa)
                .RuleFor(g => g.NgayBatDauGiangDay, (f, gv) =>
                {
                    return allAcc.First(a => a.TenDangNhap == gv.TenDangNhap).NgayTao.Date;
                })
                .RuleFor(g => g.NgayKetThucGiangDay, (f, gv) =>
                {
                    return allAcc.First(a => a.TenDangNhap == gv.TenDangNhap).NgayHetHan?.Date;
                })
                .RuleFor(g => g.TrangThai, f => true);

            var count = Math.Min(5, allAcc.Count);
            var items = faker.Generate(count);

            context.GiangViens.AddRange(items);
            context.SaveChanges();
        }


        private static void SeedHocKys(QLSVDBContext context)
        {
            context.SaveChanges();
        }

        private static void SeedHocPhans(QLSVDBContext context)
        {
            var khoas = context.Khoas.AsNoTracking().ToList();

            var faker = new Faker<HocPhan>()
                .RuleFor(hp => hp.MaHP, f => $"HP{f.Random.AlphaNumeric(4).ToUpper()}")
                .RuleFor(hp => hp.TenHP, f => f.Commerce.ProductName())
                .RuleFor(hp => hp.SoTinChi, f => f.Random.Int(1, 6))
                .RuleFor(hp => hp.BatBuoc, true)
                .RuleFor(hp => hp.MaKhoa, f => f.PickRandom(khoas).Makhoa)
                .RuleFor(hp => hp.NgayBatDauHocPhan, f =>
                    f.Date.Between(
                        DateTime.UtcNow.AddYears(-1),     
                        DateTime.UtcNow.AddMonths(1))     
                    .Date)
                .RuleFor(hp => hp.NgayKetThucHocPhan, (f, hp) =>
                {
                    if (f.Random.Bool(0.1f))
                    {
                        var years = f.Random.Int(1, 20);
                        return hp.NgayBatDauHocPhan.AddYears(years);
                    }
                    return (DateTime?)null;
                })
                .RuleFor(hp => hp.TrangThai, true);

            var items = faker.Generate(15);
            context.HocPhans.AddRange(items);
            context.SaveChanges();
        }


        private static void SeedLopHocPhans(QLSVDBContext context)
        {
            var hps = context.HocPhans.AsNoTracking().ToList();
            var gvs = context.GiangViens.AsNoTracking().ToList();
            var hks = context.HocKys.AsNoTracking().ToList();
            var tiets = context.TietHocs.AsNoTracking().ToList();

            var usedSlots = new HashSet<(string TietHocId, string Phong)>(
                context.LopHocPhans
                       .AsNoTracking()
                       .Select(l => new { l.TietHocId, l.Phong })
                       .AsEnumerable()                        
                       .Select(x => (x.TietHocId, x.Phong))
            );

            var faker = new Faker<LopHocPhan>()
                .RuleFor(l => l.MaLopHocPhan, f => $"LHP{f.Random.AlphaNumeric(5).ToUpper()}")
                .RuleFor(l => l.MaHP, f => f.PickRandom(hps).MaHP)
                .RuleFor(l => l.TenDangNhapGV, f => f.PickRandom(gvs).TenDangNhap)
                .RuleFor(l => l.MaHocKy, f => f.PickRandom(hks).MaHocKy)
                .RuleFor(l => l.NgayBatDauDay, (f, lhp) => hks.First(x => x.MaHocKy == lhp.MaHocKy).NgayBatDauHocKy)
                .RuleFor(l => l.NgayKetThucDay, (f, lhp) => hks.First(x => x.MaHocKy == lhp.MaHocKy).NgayKetThucHocKy)
                .RuleFor(l => l.SiSo, 0)
                .RuleFor(l => l.SiSoToiDa, f => f.Random.Int(30, 200))
                .RuleFor(l => l.TrangThai, true)
                .RuleFor(l => l.TietHocId, f => f.PickRandom(tiets).Id)       
                .RuleFor(l => l.Phong, f => $"{f.Random.Char('A', 'D')}{f.Random.Int(100, 499)}");

            var generated = new List<LopHocPhan>();
            const int targetCount = 8;

            while (generated.Count < targetCount)
            {
                var candidate = faker.Generate();
                var slot = (candidate.TietHocId, candidate.Phong);

                if (usedSlots.Contains(slot))
                    continue;

                generated.Add(candidate);
                usedSlots.Add(slot);
            }

            context.LopHocPhans.AddRange(generated);
            context.SaveChanges();
        }



        private static void SeedKetQuaHocTaps(QLSVDBContext context)
        {
            var svs = context.SinhViens.AsNoTracking().ToList();
            var lops = context.LopHocPhans.AsNoTracking().ToList();

            var used = context.KetQuaHocTap
                .AsNoTracking()
                .ToList()
                .Select(k => (k.TenDangNhapSV, k.MaLopHocPhan, k.MaHocKy))
                .ToHashSet();

            var faker = new Faker<KetQuaHocTap>()
                .RuleFor(kq => kq.TenDangNhapSV, f => f.PickRandom(svs).TenDangNhap)
                .RuleFor(kq => kq.MaLopHocPhan, (f, kq) =>
                {
                    var validLops = lops.Where(l => l.SiSo < l.SiSoToiDa).ToList();
                    if (!validLops.Any())
                        return null;
                    return f.PickRandom(validLops).MaLopHocPhan;
                })
                .RuleFor(kq => kq.MaHocKy, (f, kq) =>
                {
                    var lhp = lops.FirstOrDefault(l => l.MaLopHocPhan == kq.MaLopHocPhan);
                    return lhp?.MaHocKy;
                })
                .RuleFor(kq => kq.DiemQT, f => Math.Round(f.Random.Decimal(0, 10), 2))
                .RuleFor(kq => kq.DiemThi, f => Math.Round(f.Random.Decimal(0, 10), 2))
                .RuleFor(kq => kq.DiemTongKet, (f, kq) =>
                {
                    return Math.Round(kq.DiemQT * 0.4m + kq.DiemThi * 0.6m, 1);
                })
                .RuleFor(kq => kq.DiemHe4, (f, kq) =>
                {
                    return kq.DiemTongKet switch
                    {
                        >= 9.0m => 4.0m,
                        >= 8.0m => 3.6m,
                        >= 6.5m => 3.2m,
                        >= 5.0m => 2.5m,
                        >= 4.0m => 2.0m,
                        _ => 0.0m
                    };
                })
                .RuleFor(kq => kq.XepLoai, (f, kq) =>
                {
                    return kq.DiemHe4 switch
                    {
                        >= 3.6m => "A+",
                        >= 3.2m => "A",
                        >= 2.5m => "B",
                        >= 2.0m => "C",
                        >= 1.0m => "D",
                        _ => "F"
                    };
                })
                .RuleFor(kq => kq.TrangThai, true);
            var list = new List<KetQuaHocTap>();
            while (list.Count < 30)
            {
                var c = faker.Generate();
                if (c.MaLopHocPhan == null || c.MaHocKy == null)
                    continue;
                if (used.Add((c.TenDangNhapSV, c.MaLopHocPhan, c.MaHocKy)))
                    list.Add(c);
            }
            context.KetQuaHocTap.AddRange(list);
            context.SaveChanges();
            foreach (var lhp in context.LopHocPhans)
            {
                lhp.SiSo = context.KetQuaHocTap
                    .Count(kq => kq.MaLopHocPhan == lhp.MaLopHocPhan && kq.TrangThai);
            }
            context.SaveChanges();
        }
    }
}
