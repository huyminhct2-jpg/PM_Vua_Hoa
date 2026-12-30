using ShopHoa.Models;
using ShopHoa.Services;

namespace ShopHoa.Tests;

/// <summary>
/// Test bộ lọc nâng cao khách hàng (người tạo, loại, giới tính, sinh nhật,
/// ngày giao dịch cuối, tổng bán) chạy trực tiếp trên database thật.
/// Chỉ đọc dữ liệu, không ghi.
/// </summary>
internal static class BoLocKhachHangVerifier
{
    public static async Task<int> RunAsync()
    {
        var db = new DatabaseService();
        var loi = new List<string>();

        void KiemTra(string ten, bool ok, string chiTiet = "")
        {
            Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {ten}{(chiTiet == "" ? "" : $"  ({chiTiet})")}");
            if (!ok) loi.Add(ten);
        }

        // 0. Nền: danh sách không lọc.
        var (khongLoc, tongKhongLoc) = await db.GetKhachHangPagedAsync("", 1, 200, dayDuThongTin: true);
        KiemTra("Danh sách không lọc có dữ liệu", tongKhongLoc > 0, $"tổng {tongKhongLoc:N0}");

        // 1. Người tạo.
        var nguoiTao = await db.GetKhachHangNguoiTaoListAsync();
        Console.WriteLine($"Người tạo có {nguoiTao.Count} tên: {string.Join(", ", nguoiTao.Take(5))}");
        if (nguoiTao.Count > 0)
        {
            var ten = nguoiTao[0];
            var (items, tong) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { NguoiTao = ten });
            var saiTen = items.Count(i => !string.Equals((i.NguoiTaoTen ?? "").Trim(), ten.Trim(), StringComparison.OrdinalIgnoreCase));
            KiemTra($"Lọc theo người tạo '{ten}'", tong <= tongKhongLoc && saiTen == 0,
                $"tổng {tong:N0}, dòng sai tên {saiTen}");
        }
        else
        {
            Console.WriteLine("SKIP  Người tạo (database không có dữ liệu nguoi_tao_ten)");
        }

        // 2. Loại khách hàng.
        var (caNhan, tongCaNhan) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            boLoc: new BoLocKhachHang { LoaiKhachHang = "CA_NHAN" });
        KiemTra("Lọc Cá nhân chỉ ra CA_NHAN",
            tongCaNhan <= tongKhongLoc && caNhan.Count(i => !string.Equals(i.LoaiKhachHang, "CA_NHAN", StringComparison.OrdinalIgnoreCase)) == 0,
            $"tổng {tongCaNhan:N0}");
        var (congTy, tongCongTy) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            boLoc: new BoLocKhachHang { LoaiKhachHang = "DOANH_NGHIEP" });
        var saiLoai = congTy.Count(i => !string.Equals(i.LoaiKhachHang, "DOANH_NGHIEP", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(i.LoaiKhachHang, "CONG_TY", StringComparison.OrdinalIgnoreCase));
        KiemTra("Lọc Công ty chỉ ra DOANH_NGHIEP/CONG_TY",
            tongCongTy <= tongKhongLoc && saiLoai == 0, $"tổng {tongCongTy:N0}, sai {saiLoai}");

        // 3. Giới tính.
        var (nam, tongNam) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            boLoc: new BoLocKhachHang { GioiTinh = "Nam" });
        var saiNam = nam.Count(i => !string.Equals((i.GioiTinh ?? "").Trim(), "Nam", StringComparison.OrdinalIgnoreCase));
        KiemTra("Lọc giới tính Nam", tongNam <= tongKhongLoc && saiNam == 0, $"tổng {tongNam:N0}, sai {saiNam}");
        var (nu, tongNu) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            boLoc: new BoLocKhachHang { GioiTinh = "Nữ" });
        var saiNu = nu.Count(i => !string.Equals((i.GioiTinh ?? "").Trim(), "Nữ", StringComparison.OrdinalIgnoreCase));
        KiemTra("Lọc giới tính Nữ", tongNu <= tongKhongLoc && saiNu == 0, $"tổng {tongNu:N0}, sai {saiNu}");

        // 4. Sinh nhật: lấy khách có ngày sinh, lọc trúng đúng khoảng ngày-tháng đó.
        var khCoSinhNhat = khongLoc.FirstOrDefault(i => i.NgaySinh.HasValue);
        if (khCoSinhNhat != null)
        {
            var ngay = khCoSinhNhat.NgaySinh!.Value;
            var (sinhNhat, tongSinhNhat) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { SinhNhatTu = ngay, SinhNhatDen = ngay });
            var saiNgay = sinhNhat.Count(i => !i.NgaySinh.HasValue
                || i.NgaySinh.Value.Month * 100 + i.NgaySinh.Value.Day != ngay.Month * 100 + ngay.Day);
            KiemTra("Lọc sinh nhật theo ngày",
                tongSinhNhat >= 1 && tongSinhNhat <= tongKhongLoc && saiNgay == 0,
                $"ngày {ngay:dd/MM}, trúng {tongSinhNhat:N0}, sai {saiNgay}");
        }
        else
        {
            Console.WriteLine("SKIP  Sinh nhật (không có khách nào có ngày sinh)");
        }

        // 5. Ngày giao dịch cuối: dùng khách có mốc giao dịch muộn nhất.
        var khCoGiaoDich = khongLoc.Where(i => i.NgayGiaoDichCuoi.HasValue)
            .OrderByDescending(i => i.NgayGiaoDichCuoi).FirstOrDefault();
        if (khCoGiaoDich?.NgayGiaoDichCuoi != null)
        {
            var den = khCoGiaoDich.NgayGiaoDichCuoi.Value.Date;
            var (giaoDich, tongGiaoDich) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { GiaoDichCuoiTu = den.AddDays(-3650), GiaoDichCuoiDen = den });
            var saiMoc = giaoDich.Count(i => i.NgayGiaoDichCuoi.HasValue
                && (i.NgayGiaoDichCuoi.Value.Date < den.AddDays(-3650) || i.NgayGiaoDichCuoi.Value.Date > den));
            KiemTra("Lọc ngày giao dịch cuối",
                tongGiaoDich >= 1 && tongGiaoDich <= tongKhongLoc && saiMoc == 0,
                $"đến {den:dd/MM/yyyy}, trúng {tongGiaoDich:N0}, sai {saiMoc}");
        }
        else
        {
            Console.WriteLine("SKIP  Ngày giao dịch cuối (không có dữ liệu)");
        }

        // 6. Tổng bán: lọc khoảng tiền dựa trên khách có tổng bán lớn nhất.
        var khMaxBan = khongLoc.Where(i => i.TongBan > 0).OrderByDescending(i => i.TongBan).FirstOrDefault();
        if (khMaxBan != null)
        {
            var muc = khMaxBan.TongBan;
            var (tongBan, tongLoc) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { TongBanTu = muc });
            var saiTien = tongBan.Count(i => i.TongBan < muc - 1);
            KiemTra("Lọc tổng bán >= mốc",
                tongLoc >= 1 && tongLoc <= tongKhongLoc && saiTien == 0,
                $"mốc {muc:N0}đ, trúng {tongLoc:N0}, sai {saiTien}");
        }
        else
        {
            Console.WriteLine("SKIP  Tổng bán (không có dữ liệu tổng bán)");
        }

        // 7. Bộ lọc kết hợp không ra nhiều hơn không lọc.
        var (ketHop, tongKetHop) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            boLoc: new BoLocKhachHang { LoaiKhachHang = "CA_NHAN", TongBanTu = 1 });
        KiemTra("Lọc kết hợp (Cá nhân + có tổng bán)", tongKetHop <= tongKetHop && tongKetHop <= tongKhongLoc,
            $"tổng {tongKetHop:N0}");

        // 8. Thời gian tạo khách hàng: lọc 30 ngày tính tới ngày tạo muộn nhất.
        var khCoNgayTao = khongLoc.Where(i => i.NgayTao.HasValue)
            .OrderByDescending(i => i.NgayTao).FirstOrDefault();
        if (khCoNgayTao?.NgayTao != null)
        {
            var denNgay = khCoNgayTao.NgayTao.Value.Date;
            var tuNgay = denNgay.AddDays(-30);
            var (theoThoiGian, tongThoiGian) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { ThoiGianTu = tuNgay, ThoiGianDen = denNgay });
            var saiThoiGian = theoThoiGian.Count(i => !i.NgayTao.HasValue
                || i.NgayTao.Value.Date < tuNgay || i.NgayTao.Value.Date > denNgay);
            KiemTra("Lọc theo thời gian tạo (30 ngày)",
                tongThoiGian >= 1 && tongThoiGian <= tongKhongLoc && saiThoiGian == 0,
                $"từ {tuNgay:dd/MM/yyyy} đến {denNgay:dd/MM/yyyy}, trúng {tongThoiGian:N0}, sai {saiThoiGian}");
        }
        else
        {
            Console.WriteLine("SKIP  Thời gian tạo (không có dữ liệu ngay_tao)");
        }

        // 9. Nợ hiện tại: lấy khách có nợ lớn nhất, lọc >= mốc đó.
        var khNoMax = khongLoc.Where(i => i.NoHienTai > 0)
            .OrderByDescending(i => i.NoHienTai).FirstOrDefault();
        if (khNoMax != null)
        {
            var mocNo = khNoMax.NoHienTai;
            var (theoNo, tongTheoNo) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { NoHienTaiTu = mocNo });
            var saiNo = theoNo.Count(i => i.NoHienTai < mocNo - 1);
            KiemTra("Lọc nợ hiện tại >= mốc",
                tongTheoNo >= 1 && tongTheoNo <= tongKhongLoc && saiNo == 0,
                $"mốc {mocNo:N0}đ, trúng {tongTheoNo:N0}, sai {saiNo}");
        }
        else
        {
            Console.WriteLine("SKIP  Nợ hiện tại (không có khách có nợ)");
        }

        // 10. Khu vực giao hàng: chỉ kiểm khi dữ liệu tỉnh/thành có sẵn.
        var dsTinh = await db.GetKhachHangTinhThanhListAsync();
        if (dsTinh.Count > 0)
        {
            var tinh = dsTinh[0];
            var (theoTinh, tongTheoTinh) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
                boLoc: new BoLocKhachHang { TinhThanh = tinh });
            var saiTinh = theoTinh.Count(i =>
                !string.Equals((i.TinhThanh ?? "").Trim(), tinh, StringComparison.OrdinalIgnoreCase));
            KiemTra($"Lọc khu vực giao hàng theo tỉnh '{tinh}'",
                tongTheoTinh >= 1 && tongTheoTinh <= tongKhongLoc && saiTinh == 0,
                $"trúng {tongTheoTinh:N0}, sai {saiTinh}");
        }
        else
        {
            Console.WriteLine("SKIP  Khu vực giao hàng (chưa có dữ liệu tỉnh/thành)");
        }

        // 11. Trạng thái: ngưng hoạt động / tất cả.
        var (ngungHoatDong, tongNgung) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            trangThai: 0);
        KiemTra("Lọc trạng thái Ngừng hoạt động",
            tongNgung >= 1 && ngungHoatDong.All(i => !i.TrangThai),
            $"tổng {tongNgung:N0}");
        var (tatCaTrangThai, tongTatCa) = await db.GetKhachHangPagedAsync("", 1, 500, dayDuThongTin: true,
            trangThai: -1);
        KiemTra("Lọc trạng thái Tất cả", tongTatCa > tongKhongLoc,
            $"tổng {tongTatCa:N0} so với đang hoạt động {tongKhongLoc:N0}");

        Console.WriteLine(loi.Count == 0
            ? "==> ĐẠT: toàn bộ bài test bộ lọc khách hàng đã qua."
            : $"==> THẤT BẠI: {loi.Count} bài không qua.");
        return loi.Count == 0 ? 0 : 1;
    }
}
