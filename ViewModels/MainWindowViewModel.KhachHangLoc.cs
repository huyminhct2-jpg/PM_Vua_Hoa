using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopHoa.Models;

namespace ShopHoa.ViewModels;

/// <summary>
/// Bộ lọc nâng cao cho danh sách khách hàng: người tạo, loại khách hàng,
/// giới tính, sinh nhật, ngày giao dịch cuối và tổng bán.
/// </summary>
public partial class MainWindowViewModel
{
    // ===== Người tạo =====

    /// <summary>Dòng đầu của ô chọn người tạo, tương ứng không lọc theo người tạo.</summary>
    public const string CustomerNguoiTaoTatCa = "Tất cả người tạo";

    /// <summary>Danh sách tên người tạo khách hàng (lấy từ database).</summary>
    public ObservableCollection<string> CustomerNguoiTaoOptions { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string? selectedCustomerNguoiTao = CustomerNguoiTaoTatCa;

    // ===== Loại khách hàng =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    [NotifyPropertyChangedFor(nameof(IsCustomerLoaiTatCa))]
    [NotifyPropertyChangedFor(nameof(IsCustomerLoaiCaNhan))]
    [NotifyPropertyChangedFor(nameof(IsCustomerLoaiCongTy))]
    private string customerLoaiKhachHangFilter = "";

    public bool IsCustomerLoaiTatCa => string.IsNullOrWhiteSpace(CustomerLoaiKhachHangFilter);
    public bool IsCustomerLoaiCaNhan => CustomerLoaiKhachHangFilter == BoLocKhachHang.LoaiCaNhan;
    public bool IsCustomerLoaiCongTy => CustomerLoaiKhachHangFilter == BoLocKhachHang.LoaiCongTy;

    [RelayCommand]
    private void ChonLoaiKhachHang(string? loai)
        => CustomerLoaiKhachHangFilter = (loai ?? "").Trim();

    // ===== Giới tính =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    [NotifyPropertyChangedFor(nameof(IsCustomerGioiTinhTatCa))]
    [NotifyPropertyChangedFor(nameof(IsCustomerGioiTinhNam))]
    [NotifyPropertyChangedFor(nameof(IsCustomerGioiTinhNu))]
    private string customerGioiTinhFilter = "";

    public bool IsCustomerGioiTinhTatCa => string.IsNullOrWhiteSpace(CustomerGioiTinhFilter);
    public bool IsCustomerGioiTinhNam => CustomerGioiTinhFilter == BoLocKhachHang.GioiTinhNam;
    public bool IsCustomerGioiTinhNu => CustomerGioiTinhFilter == BoLocKhachHang.GioiTinhNu;

    [RelayCommand]
    private void ChonGioiTinhKhachHang(string? gioiTinh)
        => CustomerGioiTinhFilter = (gioiTinh ?? "").Trim();

    // ===== Nhóm Toàn thời gian / Tùy chỉnh dùng chung cho 3 mục ngày =====

    public const string CustomerThoiGianToanBo = "toanthoigian";
    public const string CustomerThoiGianTuyChinh = "tuychinh";

    // ===== Sinh nhật =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    [NotifyPropertyChangedFor(nameof(IsCustomerSinhNhatCustom))]
    private string customerSinhNhatFilter = CustomerThoiGianToanBo;

    [ObservableProperty] private DateTime? customerSinhNhatTu;
    [ObservableProperty] private DateTime? customerSinhNhatDen;

    public bool IsCustomerSinhNhatCustom => CustomerSinhNhatFilter == CustomerThoiGianTuyChinh;

    // ===== Thời gian tạo khách hàng =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    [NotifyPropertyChangedFor(nameof(IsCustomerThoiGianCustom))]
    private string customerThoiGianFilter = CustomerThoiGianToanBo;

    [ObservableProperty] private DateTime? customerThoiGianTu;
    [ObservableProperty] private DateTime? customerThoiGianDen;

    public bool IsCustomerThoiGianCustom => CustomerThoiGianFilter == CustomerThoiGianTuyChinh;

    // ===== Ngày giao dịch cuối =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    [NotifyPropertyChangedFor(nameof(IsCustomerGiaoDichCuoiCustom))]
    private string customerGiaoDichCuoiFilter = CustomerThoiGianToanBo;

    [ObservableProperty] private DateTime? customerGiaoDichCuoiTu;
    [ObservableProperty] private DateTime? customerGiaoDichCuoiDen;

    public bool IsCustomerGiaoDichCuoiCustom => CustomerGiaoDichCuoiFilter == CustomerThoiGianTuyChinh;

    // ===== Tổng bán =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string customerTongBanTu = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string customerTongBanDen = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    [NotifyPropertyChangedFor(nameof(IsCustomerTongBanThoiGianCustom))]
    private string customerTongBanThoiGianFilter = CustomerThoiGianToanBo;

    [ObservableProperty] private DateTime? customerTongBanTuNgay;
    [ObservableProperty] private DateTime? customerTongBanDenNgay;

    public bool IsCustomerTongBanThoiGianCustom
        => CustomerTongBanThoiGianFilter == CustomerThoiGianTuyChinh;

    // ===== Nợ hiện tại =====

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string customerNoHienTaiTu = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string customerNoHienTaiDen = "";

    // ===== Khu vực giao hàng =====

    public const string CustomerTinhThanhTatCa = "Tất cả tỉnh/thành phố";
    public const string CustomerQuanHuyenTatCa = "Tất cả quận/huyện";

    public ObservableCollection<string> CustomerTinhThanhOptions { get; } = new();
    public ObservableCollection<string> CustomerQuanHuyenOptions { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string? selectedCustomerTinhThanh = CustomerTinhThanhTatCa;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CustomerHasFilter))]
    [NotifyPropertyChangedFor(nameof(CustomerFilterButtonText))]
    private string? selectedCustomerQuanHuyen = CustomerQuanHuyenTatCa;

    public bool CoChonTinhThanhKhachHang =>
        !string.IsNullOrWhiteSpace(SelectedCustomerTinhThanh)
        && SelectedCustomerTinhThanh != CustomerTinhThanhTatCa;

    public bool CoChonQuanHuyenKhachHang =>
        !string.IsNullOrWhiteSpace(SelectedCustomerQuanHuyen)
        && SelectedCustomerQuanHuyen != CustomerQuanHuyenTatCa;

    /// <summary>Đang tự nạp danh sách khu vực nên chưa cần nạp lại quận/huyện theo tỉnh.</summary>
    private bool _dangNapKhuVucKhachHang;

    /// <summary>Đếm phiên bản nạp quận/huyện để bỏ kết quả cũ khi đổi tỉnh liên tục.</summary>
    private int _phienBanQuanHuyenKhachHang;

    partial void OnSelectedCustomerTinhThanhChanged(string? value)
    {
        if (_dangNapKhuVucKhachHang)
            return;

        _ = LoadSafelyAsync("quận/huyện khách hàng", () => NapQuanHuyenKhachHangAsync(value));
    }

    /// <summary>Bộ lọc nâng cao có đang bật điều kiện nào không (dùng cho nút "Xóa").</summary>
    public bool CoBoLocKhachHangNangCao =>
        (!string.IsNullOrWhiteSpace(SelectedCustomerNguoiTao)
            && SelectedCustomerNguoiTao != CustomerNguoiTaoTatCa)
        || !string.IsNullOrWhiteSpace(CustomerLoaiKhachHangFilter)
        || !string.IsNullOrWhiteSpace(CustomerGioiTinhFilter)
        || (IsCustomerSinhNhatCustom && (CustomerSinhNhatTu.HasValue || CustomerSinhNhatDen.HasValue))
        || (IsCustomerGiaoDichCuoiCustom
            && (CustomerGiaoDichCuoiTu.HasValue || CustomerGiaoDichCuoiDen.HasValue))
        || !string.IsNullOrWhiteSpace(CustomerTongBanTu)
        || !string.IsNullOrWhiteSpace(CustomerTongBanDen)
        || (IsCustomerTongBanThoiGianCustom
            && (CustomerTongBanTuNgay.HasValue || CustomerTongBanDenNgay.HasValue))
        || (IsCustomerThoiGianCustom
            && (CustomerThoiGianTu.HasValue || CustomerThoiGianDen.HasValue))
        || !string.IsNullOrWhiteSpace(CustomerNoHienTaiTu)
        || !string.IsNullOrWhiteSpace(CustomerNoHienTaiDen)
        || CoChonTinhThanhKhachHang
        || CoChonQuanHuyenKhachHang;

    /// <summary>Các điều kiện đang bật, dùng ghép vào nhãn nút "Bộ lọc".</summary>
    private IEnumerable<string> MoTaBoLocKhachHangNangCao()
    {
        if (!string.IsNullOrWhiteSpace(SelectedCustomerNguoiTao)
            && SelectedCustomerNguoiTao != CustomerNguoiTaoTatCa)
            yield return SelectedCustomerNguoiTao;

        if (!string.IsNullOrWhiteSpace(CustomerLoaiKhachHangFilter))
            yield return CustomerLoaiKhachHangFilter == BoLocKhachHang.LoaiCongTy ? "Công ty" : "Cá nhân";

        if (!string.IsNullOrWhiteSpace(CustomerGioiTinhFilter))
            yield return CustomerGioiTinhFilter;

        if (IsCustomerSinhNhatCustom)
            yield return "Sinh nhật";

        if (IsCustomerGiaoDichCuoiCustom)
            yield return "GD cuối";

        if (!string.IsNullOrWhiteSpace(CustomerTongBanTu)
            || !string.IsNullOrWhiteSpace(CustomerTongBanDen)
            || IsCustomerTongBanThoiGianCustom)
            yield return "Tổng bán";

        if (IsCustomerThoiGianCustom)
            yield return "Thời gian";

        if (!string.IsNullOrWhiteSpace(CustomerNoHienTaiTu)
            || !string.IsNullOrWhiteSpace(CustomerNoHienTaiDen))
            yield return "Nợ hiện tại";

        if (CoChonTinhThanhKhachHang || CoChonQuanHuyenKhachHang)
            yield return "Khu vực";
    }

    /// <summary>Nạp tên người tạo khách hàng cho ô chọn (chỉ khi chưa có).</summary>
    private async Task NapNguoiTaoKhachHangAsync()
    {
        var tenNguoiTao = await _db.GetKhachHangNguoiTaoListAsync();

        // Người tạo đang chọn có thể đã bị xoá khỏi dữ liệu → về "Tất cả".
        if (!string.IsNullOrWhiteSpace(SelectedCustomerNguoiTao)
            && SelectedCustomerNguoiTao != CustomerNguoiTaoTatCa
            && tenNguoiTao.All(t => !string.Equals(t, SelectedCustomerNguoiTao, StringComparison.OrdinalIgnoreCase)))
            SelectedCustomerNguoiTao = CustomerNguoiTaoTatCa;

        CustomerNguoiTaoOptions.Clear();
        CustomerNguoiTaoOptions.Add(CustomerNguoiTaoTatCa);

        foreach (var ten in tenNguoiTao)
            CustomerNguoiTaoOptions.Add(ten);

        await NapTinhThanhKhachHangAsync();
        await NapQuanHuyenKhachHangAsync(SelectedCustomerTinhThanh);
    }

    /// <summary>Nạp danh sách tỉnh/thành phố có khách hàng để lọc khu vực giao hàng.</summary>
    private async Task NapTinhThanhKhachHangAsync()
    {
        var dsTinh = await _db.GetKhachHangTinhThanhListAsync();

        _dangNapKhuVucKhachHang = true;
        try
        {
            if (string.IsNullOrWhiteSpace(SelectedCustomerTinhThanh))
                SelectedCustomerTinhThanh = CustomerTinhThanhTatCa;

            if (CoChonTinhThanhKhachHang
                && dsTinh.All(t => !string.Equals(t, SelectedCustomerTinhThanh, StringComparison.OrdinalIgnoreCase)))
                SelectedCustomerTinhThanh = CustomerTinhThanhTatCa;

            CustomerTinhThanhOptions.Clear();
            CustomerTinhThanhOptions.Add(CustomerTinhThanhTatCa);

            foreach (var tinh in dsTinh)
                CustomerTinhThanhOptions.Add(tinh);
        }
        finally
        {
            _dangNapKhuVucKhachHang = false;
        }
    }

    /// <summary>Nạp danh sách quận/huyện theo tỉnh/thành đang chọn.</summary>
    private async Task NapQuanHuyenKhachHangAsync(string? tinhThanh)
    {
        var tinh = CoChonTinhThanhKhachHang && tinhThanh == SelectedCustomerTinhThanh
            ? tinhThanh!.Trim()
            : "";

        var phienBan = ++_phienBanQuanHuyenKhachHang;
        var dsHuyen = await _db.GetKhachHangQuanHuyenListAsync(tinh);

        if (phienBan != _phienBanQuanHuyenKhachHang)
            return;

        if (string.IsNullOrWhiteSpace(SelectedCustomerQuanHuyen))
            SelectedCustomerQuanHuyen = CustomerQuanHuyenTatCa;

        if (CoChonQuanHuyenKhachHang
            && dsHuyen.All(h => !string.Equals(h, SelectedCustomerQuanHuyen, StringComparison.OrdinalIgnoreCase)))
            SelectedCustomerQuanHuyen = CustomerQuanHuyenTatCa;

        CustomerQuanHuyenOptions.Clear();
        CustomerQuanHuyenOptions.Add(CustomerQuanHuyenTatCa);

        foreach (var huyen in dsHuyen)
            CustomerQuanHuyenOptions.Add(huyen);
    }

    /// <summary>Xóa các điều kiện lọc nâng cao về mặc định.</summary>
    private void DatLaiBoLocKhachHangNangCao()
    {
        SelectedCustomerNguoiTao = CustomerNguoiTaoTatCa;
        CustomerLoaiKhachHangFilter = "";
        CustomerGioiTinhFilter = "";
        CustomerSinhNhatFilter = CustomerThoiGianToanBo;
        CustomerSinhNhatTu = null;
        CustomerSinhNhatDen = null;
        CustomerGiaoDichCuoiFilter = CustomerThoiGianToanBo;
        CustomerGiaoDichCuoiTu = null;
        CustomerGiaoDichCuoiDen = null;
        CustomerTongBanTu = "";
        CustomerTongBanDen = "";
        CustomerTongBanThoiGianFilter = CustomerThoiGianToanBo;
        CustomerTongBanTuNgay = null;
        CustomerTongBanDenNgay = null;
        CustomerThoiGianFilter = CustomerThoiGianToanBo;
        CustomerThoiGianTu = null;
        CustomerThoiGianDen = null;
        CustomerNoHienTaiTu = "";
        CustomerNoHienTaiDen = "";
        SelectedCustomerTinhThanh = CustomerTinhThanhTatCa;
        SelectedCustomerQuanHuyen = CustomerQuanHuyenTatCa;
    }

    /// <summary>
    /// Dựng bộ lọc khách hàng từ các ô đang nhập. Trả null kèm lời nhắc khi
    /// giá trị nhập chưa hợp lệ (tiền không phải số, khoảng ngày ngược...).
    /// </summary>
    private BoLocKhachHang? TaoBoLocKhachHang(out string? loi)
    {
        loi = null;
        var loc = new BoLocKhachHang();

        if (!string.IsNullOrWhiteSpace(SelectedCustomerNguoiTao)
            && SelectedCustomerNguoiTao != CustomerNguoiTaoTatCa)
            loc.NguoiTao = SelectedCustomerNguoiTao.Trim();

        if (!string.IsNullOrWhiteSpace(CustomerLoaiKhachHangFilter))
            loc.LoaiKhachHang = CustomerLoaiKhachHangFilter.Trim();

        if (!string.IsNullOrWhiteSpace(CustomerGioiTinhFilter))
            loc.GioiTinh = CustomerGioiTinhFilter.Trim();

        // Sinh nhật chỉ lọc theo tháng-ngày nên cần đủ khoảng từ-đến.
        if (IsCustomerSinhNhatCustom)
        {
            if (!CustomerSinhNhatTu.HasValue || !CustomerSinhNhatDen.HasValue)
            {
                loi = "Anh chọn đủ 'Từ ngày' và 'Đến ngày' cho mục Sinh nhật.";
                return null;
            }

            loc.SinhNhatTu = CustomerSinhNhatTu.Value.Date;
            loc.SinhNhatDen = CustomerSinhNhatDen.Value.Date;
        }

        if (IsCustomerGiaoDichCuoiCustom)
        {
            if (!CustomerGiaoDichCuoiTu.HasValue || !CustomerGiaoDichCuoiDen.HasValue)
            {
                loi = "Anh chọn đủ 'Từ ngày' và 'Đến ngày' cho mục Ngày giao dịch cuối.";
                return null;
            }

            if (CustomerGiaoDichCuoiTu.Value.Date > CustomerGiaoDichCuoiDen.Value.Date)
            {
                loi = "'Từ ngày' của Ngày giao dịch cuối không được lớn hơn 'Đến ngày'.";
                return null;
            }

            loc.GiaoDichCuoiTu = CustomerGiaoDichCuoiTu.Value.Date;
            loc.GiaoDichCuoiDen = CustomerGiaoDichCuoiDen.Value.Date;
        }

        if (!string.IsNullOrWhiteSpace(CustomerTongBanTu))
        {
            if (!TryParseMoney(CustomerTongBanTu, out var tu) || tu < 0)
            {
                loi = "Giá trị 'Từ' của Tổng bán không hợp lệ.";
                return null;
            }

            loc.TongBanTu = tu;
        }

        if (!string.IsNullOrWhiteSpace(CustomerTongBanDen))
        {
            if (!TryParseMoney(CustomerTongBanDen, out var den) || den < 0)
            {
                loi = "Giá trị 'Tới' của Tổng bán không hợp lệ.";
                return null;
            }

            loc.TongBanDen = den;
        }

        if (loc.TongBanTu.HasValue && loc.TongBanDen.HasValue
            && loc.TongBanTu.Value > loc.TongBanDen.Value)
        {
            loi = "Giá trị 'Từ' của Tổng bán không được lớn hơn 'Tới'.";
            return null;
        }

        if (IsCustomerTongBanThoiGianCustom)
        {
            if (!CustomerTongBanTuNgay.HasValue || !CustomerTongBanDenNgay.HasValue)
            {
                loi = "Anh chọn đủ 'Từ ngày' và 'Đến ngày' cho phần Thời gian của Tổng bán.";
                return null;
            }

            if (CustomerTongBanTuNgay.Value.Date > CustomerTongBanDenNgay.Value.Date)
            {
                loi = "'Từ ngày' của Tổng bán không được lớn hơn 'Đến ngày'.";
                return null;
            }

            loc.TongBanTuNgay = CustomerTongBanTuNgay.Value.Date;
            loc.TongBanDenNgay = CustomerTongBanDenNgay.Value.Date;
        }

        if (IsCustomerThoiGianCustom)
        {
            if (!CustomerThoiGianTu.HasValue || !CustomerThoiGianDen.HasValue)
            {
                loi = "Anh chọn đủ 'Từ ngày' và 'Đến ngày' cho mục Thời gian.";
                return null;
            }

            if (CustomerThoiGianTu.Value.Date > CustomerThoiGianDen.Value.Date)
            {
                loi = "'Từ ngày' của Thời gian không được lớn hơn 'Đến ngày'.";
                return null;
            }

            loc.ThoiGianTu = CustomerThoiGianTu.Value.Date;
            loc.ThoiGianDen = CustomerThoiGianDen.Value.Date;
        }

        if (!string.IsNullOrWhiteSpace(CustomerNoHienTaiTu))
        {
            if (!TryParseMoney(CustomerNoHienTaiTu, out var noTu) || noTu < 0)
            {
                loi = "Giá trị 'Từ' của Nợ hiện tại không hợp lệ.";
                return null;
            }

            loc.NoHienTaiTu = noTu;
        }

        if (!string.IsNullOrWhiteSpace(CustomerNoHienTaiDen))
        {
            if (!TryParseMoney(CustomerNoHienTaiDen, out var noDen) || noDen < 0)
            {
                loi = "Giá trị 'Tới' của Nợ hiện tại không hợp lệ.";
                return null;
            }

            loc.NoHienTaiDen = noDen;
        }

        if (loc.NoHienTaiTu.HasValue && loc.NoHienTaiDen.HasValue
            && loc.NoHienTaiTu.Value > loc.NoHienTaiDen.Value)
        {
            loi = "Giá trị 'Từ' của Nợ hiện tại không được lớn hơn 'Tới'.";
            return null;
        }

        if (CoChonTinhThanhKhachHang)
            loc.TinhThanh = SelectedCustomerTinhThanh!.Trim();

        if (CoChonQuanHuyenKhachHang)
            loc.QuanHuyen = SelectedCustomerQuanHuyen!.Trim();

        return loc;
    }
}
