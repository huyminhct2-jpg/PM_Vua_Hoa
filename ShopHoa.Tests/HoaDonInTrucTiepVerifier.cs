using System;
using System.Collections.Generic;
using System.Linq;
using ShopHoa.Models;
using ShopHoa.Services;

namespace ShopHoa.Tests;

/// <summary>
/// Kiểm thử bản in hóa đơn trực tiếp (GDI+): bộ dựng lệnh vẽ không phụ thuộc
/// máy in nên chạy được cả trên Linux. Kiểm 3 khổ giấy, hóa đơn thường, có
/// công nợ, đã hủy, và tính toàn vẹn của bảng (số cột khớp tỉ lệ/tỉ lệ căng).
/// </summary>
internal static class HoaDonInTrucTiepVerifier
{
    public static int Run()
    {
        if (!KiemTraKho("80mm", TaoHoaDon(ThongTinTiem.KhoGiay80))
            || !KiemTraKho("58mm", TaoHoaDon(ThongTinTiem.KhoGiay58))
            || !KiemTraKho("A4", TaoHoaDon(ThongTinTiem.KhoGiayA4))
            || !KiemTraCongNo(ThongTinTiem.KhoGiay80)
            || !KiemTraDaHuy(ThongTinTiem.KhoGiay80)
            || !KiemTraHoaDonTrong(ThongTinTiem.KhoGiay80))
        {
            return 1;
        }

        Console.WriteLine("Bản in hóa đơn trực tiếp: 3 khổ giấy, công nợ, hủy, hóa đơn trống đều dựng lệnh đúng.");
        return 0;
    }

    private static HoaDonBanHangReceipt TaoHoaDon(string kho)
    {
        var tiem = ThongTinTiem.TaoMacDinh();
        tiem.KhoGiayIn = kho;

        return new HoaDonBanHangReceipt
        {
            MaHoaDon = "HD261229-001",
            ThoiGianBan = new DateTime(2026, 12, 29, 16, 58, 0),
            TenKhachHang = "Khách lẻ",
            TenNhanVien = "Quản trị viên",
            Items =
            [
                new HoaDonBanHangReceiptItem
                {
                    TenSanPham = "Hồng Đỏ ECU", DonViTinh = "Bó", SoLuong = 1m,
                    DonGia = 100000m, ThanhTien = 100000m
                },
                new HoaDonBanHangReceiptItem
                {
                    TenSanPham = "Hồng Vy", DonViTinh = "Bó", SoLuong = 5m,
                    DonGia = 80000m, ThanhTien = 400000m, GhiChu = "Hồng đại"
                },
                new HoaDonBanHangReceiptItem
                {
                    TenSanPham = "Hồng vàng Helen", DonViTinh = "Bó", SoLuong = 2m,
                    DonGia = 100000m, ThanhTien = 200000m
                }
            ],
            TongTienHang = 700000m,
            KhachCanTra = 700000m,
            TienKhachDua = 700000m,
            TienThucNhan = 700000m,
            TienThanhToanDonHang = 700000m,
            TienThoi = 0m,
            ConNo = 0m,
            ThongTinTiem = tiem
        };
    }

    private static bool KiemTraKho(string ten, HoaDonBanHangReceipt hd)
    {
        var lenh = HoaDonInTrucTiep.DungLenh(hd);

        if (lenh.Count == 0)
        {
            Console.WriteLine($"Khổ {ten}: không dựng được lệnh nào.");
            return false;
        }

        var chu = lenh.OfType<HoaDonInTrucTiep.DongChu>().Select(x => x.Text).ToList();
        var cap = lenh.OfType<HoaDonInTrucTiep.DongCap>().ToList();

        if (!chu.Any(t => t.Contains("HÓA ĐƠN BÁN HÀNG")))
        {
            Console.WriteLine($"Khổ {ten}: thiếu tiêu đề HÓA ĐƠN BÁN HÀNG.");
            return false;
        }

        if (!cap.Any(c => c.Nhan == "Mã hóa đơn" && c.GiaTri == "HD261229-001"))
        {
            Console.WriteLine($"Khổ {ten}: thiếu mã hóa đơn.");
            return false;
        }

        if (!KiemTraBang(lenh, ten))
            return false;

        // Đơn giá / thành tiền phải có trong bảng, định dạng vi-VN (chấm ngăn nghìn)
        var bang = lenh.OfType<HoaDonInTrucTiep.DongBang>().ToList();

        if (!bang.Any(r => r.O.Any(o => o.Contains("100.000"))))
        {
            Console.WriteLine($"Khổ {ten}: thiếu số tiền định dạng vi-VN.");
            return false;
        }

        return true;
    }

    private static bool KiemTraBang(List<HoaDonInTrucTiep.Lenh> lenh, string ten)
    {
        foreach (var r in lenh.OfType<HoaDonInTrucTiep.DongBang>())
        {
            if (r.O.Length != r.TiLe.Length || r.O.Length != r.Can.Length)
            {
                Console.WriteLine(
                    $"Khổ {ten}: bảng lệch cột ({r.O.Length} ô / {r.TiLe.Length} tỉ lệ / {r.Can.Length} căn lề).");
                return false;
            }

            var tong = r.TiLe.Sum();
            if (Math.Abs(tong - 1f) > 0.0001f)
            {
                Console.WriteLine($"Khổ {ten}: tổng tỉ lệ cột = {tong}, phải bằng 1.");
                return false;
            }
        }

        return true;
    }

    private static bool KiemTraCongNo(string kho)
    {
        var hd = TaoHoaDon(kho);
        hd.KhachHangId = 1;
        hd.TongNo = -320000m;
        hd.NoCu = 5000000m;
        hd.TienKhachDua = 0m;

        var lenh = HoaDonInTrucTiep.DungLenh(hd);
        var cap = lenh.OfType<HoaDonInTrucTiep.DongCap>().ToList();

        if (!cap.Any(c => c.Nhan == "Nợ cũ" && c.GiaTri == "5.000.000 đ")
            || !cap.Any(c => c.Nhan == "Còn lại" && c.GiaTri == "-320.000 đ"))
        {
            Console.WriteLine("Hóa đơn có công nợ: thiếu dòng Nợ cũ / Còn lại.");
            return false;
        }

        return true;
    }

    private static bool KiemTraDaHuy(string kho)
    {
        var hd = TaoHoaDon(kho);
        hd.TrangThaiHoaDon = "DA_HUY";
        hd.LyDoHuy = "Nhập sai";
        hd.TenNguoiHuy = "Quản trị viên";
        hd.ThoiGianHuy = new DateTime(2026, 12, 29, 17, 0, 0);
        hd.MaHoaDonThayThe = "HD261229-002";

        var lenh = HoaDonInTrucTiep.DungLenh(hd);
        var chu = lenh.OfType<HoaDonInTrucTiep.DongChu>().Select(x => x.Text).ToList();
        var cap = lenh.OfType<HoaDonInTrucTiep.DongCap>().ToList();

        if (!chu.Any(t => t == "HÓA ĐƠN ĐÃ HỦY")
            || !cap.Any(c => c.Nhan == "Lý do" && c.GiaTri == "Nhập sai")
            || !cap.Any(c => c.Nhan == "Hóa đơn thay thế" && c.GiaTri == "HD261229-002"))
        {
            Console.WriteLine("Hóa đơn đã hủy: thiếu cảnh báo / lý do / hóa đơn thay thế.");
            return false;
        }

        return true;
    }

    private static bool KiemTraHoaDonTrong(string kho)
    {
        var hd = TaoHoaDon(kho);
        hd.Items.Clear();

        var lenh = HoaDonInTrucTiep.DungLenh(hd);

        if (lenh.Count == 0 || !KiemTraBang(lenh, kho))
        {
            Console.WriteLine("Hóa đơn không có sản phẩm: dựng lệnh lỗi.");
            return false;
        }

        return true;
    }
}
