namespace ShopHoa.Models;

/// <summary>
/// Bộ lọc nâng cao cho danh sách khách hàng: người tạo, loại khách hàng,
/// giới tính, sinh nhật, ngày giao dịch cuối, tổng bán, thời gian tạo,
/// nợ hiện tại và khu vực giao hàng.
///
/// Mọi điều kiện đều được đưa thẳng xuống SQL (WHERE / COUNT) chứ không lọc
/// trên giao diện, nên danh sách vẫn nhanh khi bảng khach_hang có hàng nghìn dòng.
/// </summary>
public sealed class BoLocKhachHang
{
    /// <summary>Loại khách hàng: cá nhân (mặc định của phần mềm).</summary>
    public const string LoaiCaNhan = "CA_NHAN";

    /// <summary>Loại khách hàng: doanh nghiệp / công ty.</summary>
    public const string LoaiCongTy = "DOANH_NGHIEP";

    /// <summary>Giới tính Nam (đúng giá trị lưu trong database).</summary>
    public const string GioiTinhNam = "Nam";

    /// <summary>Giới tính Nữ (đúng giá trị lưu trong database).</summary>
    public const string GioiTinhNu = "Nữ";

    /// <summary>Tên người tạo khách hàng (khớp cột nguoi_tao_ten). Rỗng = tất cả.</summary>
    public string? NguoiTao { get; set; }

    /// <summary>CA_NHAN / DOANH_NGHIEP. Rỗng = tất cả.</summary>
    public string? LoaiKhachHang { get; set; }

    /// <summary>Nam / Nữ. Rỗng = tất cả.</summary>
    public string? GioiTinh { get; set; }

    /// <summary>Sinh nhật: ngày bắt đầu khoảng (chỉ so tháng-ngày, không so năm). Null = không lọc.</summary>
    public DateTime? SinhNhatTu { get; set; }

    /// <summary>Sinh nhật: ngày kết thúc khoảng (chỉ so tháng-ngày, không so năm). Null = không lọc.</summary>
    public DateTime? SinhNhatDen { get; set; }

    /// <summary>Ngày giao dịch cuối: từ ngày (tính từ 00:00). Null = không lọc.</summary>
    public DateTime? GiaoDichCuoiTu { get; set; }

    /// <summary>Ngày giao dịch cuối: đến ngày (tính hết ngày 23:59:59). Null = không lọc.</summary>
    public DateTime? GiaoDichCuoiDen { get; set; }

    /// <summary>Tổng bán: giá trị nhỏ nhất. Null = không giới hạn.</summary>
    public decimal? TongBanTu { get; set; }

    /// <summary>Tổng bán: giá trị lớn nhất. Null = không giới hạn.</summary>
    public decimal? TongBanDen { get; set; }

    /// <summary>Tổng bán: chỉ tính hóa đơn từ ngày này. Null = toàn thời gian.</summary>
    public DateTime? TongBanTuNgay { get; set; }

    /// <summary>Tổng bán: chỉ tính hóa đơn đến hết ngày này. Null = toàn thời gian.</summary>
    public DateTime? TongBanDenNgay { get; set; }

    /// <summary>Thời gian tạo khách hàng: từ ngày (tính từ 00:00). Null = không lọc.</summary>
    public DateTime? ThoiGianTu { get; set; }

    /// <summary>Thời gian tạo khách hàng: đến ngày (tính hết ngày 23:59:59). Null = không lọc.</summary>
    public DateTime? ThoiGianDen { get; set; }

    /// <summary>Nợ hiện tại: giá trị nhỏ nhất. Null = không giới hạn.</summary>
    public decimal? NoHienTaiTu { get; set; }

    /// <summary>Nợ hiện tại: giá trị lớn nhất. Null = không giới hạn.</summary>
    public decimal? NoHienTaiDen { get; set; }

    /// <summary>Khu vực giao hàng: tỉnh/thành phố. Rỗng = tất cả.</summary>
    public string? TinhThanh { get; set; }

    /// <summary>Khu vực giao hàng: quận/huyện. Rỗng = tất cả.</summary>
    public string? QuanHuyen { get; set; }

    /// <summary>Có điều kiện nào của bộ lọc nâng cao đang bật hay không.</summary>
    public bool CoDieuKien =>
        !string.IsNullOrWhiteSpace(NguoiTao)
        || !string.IsNullOrWhiteSpace(LoaiKhachHang)
        || !string.IsNullOrWhiteSpace(GioiTinh)
        || SinhNhatTu.HasValue
        || SinhNhatDen.HasValue
        || GiaoDichCuoiTu.HasValue
        || GiaoDichCuoiDen.HasValue
        || TongBanTu.HasValue
        || TongBanDen.HasValue
        || TongBanTuNgay.HasValue
        || TongBanDenNgay.HasValue
        || ThoiGianTu.HasValue
        || ThoiGianDen.HasValue
        || NoHienTaiTu.HasValue
        || NoHienTaiDen.HasValue
        || !string.IsNullOrWhiteSpace(TinhThanh)
        || !string.IsNullOrWhiteSpace(QuanHuyen);
}
