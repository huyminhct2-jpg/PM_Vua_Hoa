using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Globalization;
using ShopHoa.Models;

namespace ShopHoa.Services;

/// <summary>
/// In hóa đơn bán hàng TRỰC TIẾP vào máy in mặc định bằng GDI+ (chỉ Windows).
/// <para>
/// Trước đây nút In mở file HTML bằng trình duyệt rồi bắt người dùng bấm in
/// trong trang web. Cách đó hay ra chữ xám/nhòe trên máy in nhiệt vì trình
/// duyệt vẽ chữ có khử răng cưa (antialias) còn máy in chỉ có 1 bit đen/trắng,
/// và thêm 2 bước thao tác. Ổ đây vẽ thẳng bằng GDI+ với chế độ
/// <see cref="TextRenderingHint.SingleBitPerPixelGridFit"/> nên chữ ra đen,
/// sắc, in một phát là xong.
/// </para>
/// </summary>
public static class HoaDonInTrucTiep
{
    /// <summary>In trên Windows luôn được; máy khác thì trả về false để dùng HTML.</summary>
    public static bool CoHoTro => OperatingSystem.IsWindows();

    /// <summary>
    /// In hóa đơn ra máy in mặc định. Trả về true nếu đã gửi lệnh in xong.
    /// </summary>
    public static bool In(HoaDonBanHangReceipt receipt, out string loi)
    {
        loi = "";

        if (!CoHoTro)
        {
            loi = "Chỉ in trực tiếp được trên Windows.";
            return false;
        }

        try
        {
            var lenh = DungLenh(receipt);
            using var may = new MayIn(lenh, $"Hóa đơn {receipt.MaHoaDon}", receipt.ThongTinTiem);
            may.In();
            return true;
        }
        catch (Exception ex)
        {
            loi = ex.Message;
            return false;
        }
    }

    // =====================================================================
    // MÔ TẢ BẢN IN: danh sách lệnh vẽ, dùng chung cho cả 3 khổ giấy
    // =====================================================================

    internal enum CanLe { Trai, Giua, Phai }

    internal enum KieuChu { Thuong, Dam, Nghieng, DamNghieng }

    internal enum CoChu { Nho, Thuong, Vua, Lon, RatLon }

    internal abstract class Lenh { }

    internal sealed class DongChu : Lenh
    {
        public string Text = "";
        public KieuChu Kieu = KieuChu.Thuong;
        public CoChu Co = CoChu.Thuong;
        public CanLe Can = CanLe.Trai;
        public float SauMm = 0.5f;
    }

    internal sealed class DongCap : Lenh
    {
        public string Nhan = "";
        public string GiaTri = "";
        public KieuChu Kieu = KieuChu.Thuong;
        public CoChu Co = CoChu.Thuong;
        public float SauMm = 0.7f;
    }

    internal sealed class DuongKe : Lenh
    {
        public float SauMm = 2.4f;
    }

    internal sealed class DongBang : Lenh
    {
        public string[] O = [];
        public float[] TiLe = [];
        public CanLe[] Can = [];
        public bool Dam;
        public bool KeDuoi = true;
        public float SauMm = 0.4f;
    }

    internal sealed class DongAnh : Lenh
    {
        public string DuongDan = "";
        public float RongMm = 30f;
        public float CaoMm = 18f;
        public CanLe Can = CanLe.Giua;
        public float SauMm = 1f;
    }

    internal static List<Lenh> DungLenh(HoaDonBanHangReceipt receipt)
    {
        var tiem = receipt.ThongTinTiem ?? new ThongTinTiem();
        var kho = tiem.KhoGiayHienThi;
        var k58 = kho == ThongTinTiem.KhoGiay58;

        var ds = new List<Lenh>();

        void Them(string text, KieuChu kieu = KieuChu.Thuong, CoChu co = CoChu.Thuong,
            CanLe can = CanLe.Trai, float sau = 0.5f)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;
            ds.Add(new DongChu { Text = text.Trim(), Kieu = kieu, Co = co, Can = can, SauMm = sau });
        }

        void Cap(string nhan, string giaTri, KieuChu kieu = KieuChu.Thuong,
            CoChu co = CoChu.Thuong, float sau = 0.7f)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                return;
            ds.Add(new DongCap { Nhan = nhan, GiaTri = giaTri.Trim(), Kieu = kieu, Co = co, SauMm = sau });
        }

        void Kenh(string viTri)
        {
            foreach (var k in tiem.KenhLienHes
                         .Where(x => x.HienThi && x.ViTriHienThi == viTri
                             && !string.IsNullOrWhiteSpace(x.Ten)
                             && !string.IsNullOrWhiteSpace(x.NoiDung))
                         .OrderBy(x => x.ThuTu))
            {
                ds.Add(new DongChu
                {
                    Text = $"{k.Ten.Trim()}: {k.NoiDung.Trim()}",
                    Kieu = KieuChu.Thuong,
                    Co = CoChu.Thuong,
                    Can = CanLe.Giua,
                    SauMm = 0.3f
                });
            }
        }

        // ----- 1. Thông tin cửa hàng -----
        if (tiem.HienThiLogo && !string.IsNullOrWhiteSpace(tiem.DuongDanLogo)
            && File.Exists(tiem.DuongDanLogo))
        {
            ds.Add(new DongAnh
            {
                DuongDan = tiem.DuongDanLogo,
                RongMm = k58 ? 26f : 34f,
                CaoMm = 16f,
                Can = CanLe.Giua,
                SauMm = 1.2f
            });
        }

        Them(tiem.TenTiem, KieuChu.Dam, CoChu.RatLon, CanLe.Giua, 0.6f);
        Them(tiem.DiaChiHienThi, co: CoChu.Thuong, can: CanLe.Giua, sau: 0.3f);
        Them(tiem.SoDienThoaiHienThi, co: CoChu.Thuong, can: CanLe.Giua, sau: 0.3f);
        Kenh(KenhLienHe.ViTriDau);
        Them(tiem.MaSoThueHienThi, co: CoChu.Thuong, can: CanLe.Giua, sau: 0.4f);

        ds.Add(new DuongKe());

        // ----- 2. Đầu hóa đơn -----
        Them("HÓA ĐƠN BÁN HÀNG", KieuChu.Dam, CoChu.Lon, CanLe.Giua, 1.2f);

        if (receipt.LaHoaDonDaHuy)
        {
            Them("HÓA ĐƠN ĐÃ HỦY", KieuChu.Dam, CoChu.Vua, CanLe.Trai, 0.4f);
            Cap("Lý do", receipt.LyDoHuy ?? "Không rõ", KieuChu.Dam, CoChu.Thuong, 0.4f);
            Cap("Người hủy", $"{receipt.TenNguoiHuyHienThi} — {receipt.ThoiGianHuyText}",
                KieuChu.Dam, CoChu.Thuong, 0.4f);

            if (receipt.CoHoaDonThayThe)
                Cap("Hóa đơn thay thế", receipt.MaHoaDonThayThe ?? "", KieuChu.Dam, CoChu.Thuong, 0.4f);

            ds.Add(new DuongKe());
        }

        Cap("Mã hóa đơn", receipt.MaHoaDon, KieuChu.Dam, CoChu.Thuong, 0.3f);
        Cap("Ngày giờ bán", receipt.ThoiGianBan.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
            KieuChu.Dam, CoChu.Thuong, 0.3f);

        if (!string.IsNullOrWhiteSpace(receipt.TenNhanVien))
            Cap("Nhân viên", receipt.TenNhanVien, KieuChu.Dam, CoChu.Thuong, 0.3f);

        Cap("Khách hàng",
            string.IsNullOrWhiteSpace(receipt.TenKhachHang) ? "Khách lẻ" : receipt.TenKhachHang,
            KieuChu.Dam, CoChu.Thuong, 0.3f);

        Cap("SĐT khách", receipt.SoDienThoaiHienThi, KieuChu.Dam, CoChu.Thuong, 0.3f);

        if (receipt.HienThiDiaChiKhachHang)
            Cap("Địa chỉ", receipt.DiaChiHienThi, KieuChu.Dam, CoChu.Thuong, 0.3f);

        if (receipt.CoHoaDonGoc)
            Cap("Thay thế HĐ", receipt.MaHoaDonGoc ?? "", KieuChu.Dam, CoChu.Thuong, 0.3f);

        ds.Add(new DuongKe());

        // ----- 3. Danh sách sản phẩm -----
        var stt = 0;

        if (k58)
        {
            ds.Add(new DongBang
            {
                O = ["#", "Tên sản phẩm", "Thành tiền"],
                TiLe = [0.08f, 0.62f, 0.30f],
                Can = [CanLe.Giua, CanLe.Trai, CanLe.Phai],
                Dam = true,
                SauMm = 0.5f
            });

            foreach (var item in receipt.Items)
            {
                stt++;
                var ten = item.TenSanPham;
                var sub = "";
                if (!string.IsNullOrWhiteSpace(item.GhiChu))
                    sub += "\n" + item.GhiChu;
                sub += "\nSL: " + SoLuong(item.SoLuong);
                if (!string.IsNullOrWhiteSpace(item.DonViTinh))
                    sub += " " + item.DonViTinh.Trim();
                sub += " × " + Tien(item.DonGia);

                ds.Add(new DongBang
                {
                    O = [stt.ToString(), ten + sub, TienSo(item.ThanhTien)],
                    TiLe = [0.08f, 0.62f, 0.30f],
                    Can = [CanLe.Giua, CanLe.Trai, CanLe.Phai],
                    SauMm = 0.4f
                });
            }
        }
        else
        {
            ds.Add(new DongBang
            {
                O = ["STT", "Tên sản phẩm", "ĐVT", "SL", "Đơn giá", "Thành tiền"],
                TiLe = [0.07f, 0.35f, 0.10f, 0.08f, 0.18f, 0.22f],
                Can = [CanLe.Giua, CanLe.Trai, CanLe.Giua, CanLe.Giua, CanLe.Phai, CanLe.Phai],
                Dam = true,
                SauMm = 0.5f
            });

            foreach (var item in receipt.Items)
            {
                stt++;
                var ten = item.TenSanPham;
                if (!string.IsNullOrWhiteSpace(item.GhiChu))
                    ten += "\n" + item.GhiChu;

                ds.Add(new DongBang
                {
                    O =
                    [
                        stt.ToString(), ten, item.DonViTinh ?? "",
                        SoLuong(item.SoLuong), TienSo(item.DonGia), TienSo(item.ThanhTien)
                    ],
                    TiLe = [0.07f, 0.35f, 0.10f, 0.08f, 0.18f, 0.22f],
                    Can = [CanLe.Giua, CanLe.Trai, CanLe.Giua, CanLe.Giua, CanLe.Phai, CanLe.Phai],
                    SauMm = 0.4f
                });
            }
        }

        ds.Add(new DuongKe());

        // ----- 4. Tổng kết thanh toán -----
        Cap("Tổng tiền hàng", Tien(receipt.TongTienHang), sau: 0.4f);

        if (receipt.GiamGia > 0)
            Cap("Giảm giá", Tien(-receipt.GiamGia), sau: 0.4f);

        Cap("Tổng thanh toán", Tien(receipt.KhachCanTra), KieuChu.Dam, CoChu.Lon, 0.6f);

        if (receipt.HienThiCongNo)
        {
            Cap("Nợ cũ", Tien(receipt.NoCu ?? 0m), sau: 0.3f);

            if (receipt.CoSoDuTraTruocDauHoaDon)
                Cap("Số dư trả trước", Tien(-receipt.SoDuTraTruocDauHoaDon), sau: 0.3f);

            Cap("Tổng nợ cần thu", Tien(receipt.TongNoTruocThanhToan), KieuChu.Dam, sau: 0.3f);
            Cap("Khách đưa", Tien(receipt.TienThucNhan), sau: 0.3f);
            Cap("Thanh toán đơn hàng", Tien(receipt.TienThanhToanDonHang), sau: 0.3f);

            if (receipt.CoSoDuTraTruocDauHoaDon)
                Cap("Cấn trừ số dư trả trước", Tien(-receipt.TienTraTruocSuDungHienThi), sau: 0.3f);

            Cap("Tiền thối", Tien(receipt.TienThoi), sau: 0.3f);

            if (receipt.TienDuCanTruCongNo > 0)
                Cap("Cấn trừ công nợ cũ", Tien(receipt.TienDuCanTruCongNo), sau: 0.3f);

            Cap("Còn lại", Tien(receipt.TongNo ?? 0m), KieuChu.Dam, CoChu.Vua, 0.4f);
            ds.Add(new DongChu { Text = receipt.DienGiaiCongNo, Co = CoChu.Nho, SauMm = 0.6f });
        }
        else
        {
            if (receipt.TienKhachDua > 0)
                Cap("Tiền khách đưa", Tien(receipt.TienKhachDua), sau: 0.3f);

            if (receipt.KhachDaThanhToan > 0 && receipt.KhachDaThanhToan != receipt.TienKhachDua)
                Cap("Khách đã trả", Tien(receipt.KhachDaThanhToan), sau: 0.3f);

            Cap("Tiền thừa", Tien(receipt.TienThoi), sau: 0.4f);

            if (receipt.ConNo > 0)
                Cap("Công nợ còn lại", Tien(receipt.ConNo), KieuChu.Dam, CoChu.Vua, 0.4f);

            if (receipt.TienDuCanTruCongNo > 0)
                Cap("Tiền dư cấn trừ công nợ", Tien(-receipt.TienDuCanTruCongNo), sau: 0.4f);
        }

        // ----- Ghi chú / kênh liên hệ / ngân hàng -----
        if (!string.IsNullOrWhiteSpace(receipt.GhiChu))
        {
            ds.Add(new DuongKe());
            Them("Ghi chú: " + receipt.GhiChu.Trim(), KieuChu.Thuong, CoChu.Thuong, CanLe.Trai, 0.5f);
        }

        Kenh(KenhLienHe.ViTriCuoi);

        if (tiem.CoThongTinNganHang)
        {
            Them("Thông tin ngân hàng", KieuChu.Dam, CoChu.Thuong, CanLe.Giua, 0.3f);
            Them(tiem.StkHienThi, co: CoChu.Nho, can: CanLe.Giua, sau: 0.5f);
        }

        // ----- 5. QR + lời cảm ơn -----
        if (tiem.HienThiQr && !string.IsNullOrWhiteSpace(tiem.DuongDanQr)
            && File.Exists(tiem.DuongDanQr))
        {
            ds.Add(new DuongKe());

            var can = tiem.ViTriQrHienThi switch
            {
                ThongTinTiem.ViTriTrai => CanLe.Trai,
                ThongTinTiem.ViTriPhai => CanLe.Phai,
                _ => CanLe.Giua
            };

            var co = Math.Clamp(tiem.KichThuocQrHienThi, 16, 80);

            ds.Add(new DongAnh
            {
                DuongDan = tiem.DuongDanQr,
                RongMm = co,
                CaoMm = co,
                Can = can,
                SauMm = 0.8f
            });

            Them("Quét mã để thanh toán / liên hệ", co: CoChu.Nho, can: can, sau: 0.8f);
        }

        ds.Add(new DuongKe());
        Them(tiem.LoiCamOnHienThi, KieuChu.DamNghieng, CoChu.Thuong, CanLe.Giua, 0.6f);

        return ds;
    }

    private static string Tien(decimal giaTri) => giaTri.ToString("N0", Vi) + " đ";

    private static string TienSo(decimal giaTri) => giaTri.ToString("N0", Vi);

    private static string SoLuong(decimal soLuong) =>
        soLuong == decimal.Truncate(soLuong)
            ? soLuong.ToString("N0", Vi)
            : soLuong.ToString("N2", Vi);

    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    // =====================================================================
    // MÁY VẼ GDI+
    // =====================================================================

    private sealed class MayIn : IDisposable
    {
        private readonly List<Lenh> _lenh;
        private readonly ThongTinTiem _tiem;
        private readonly PrintDocument _doc = new();
        private readonly Dictionary<string, Font> _fonts = new();
        private readonly Dictionary<string, Image?> _anh = new();
        private readonly StringFormat _sf = new();

        private int _i;
        private float _y;
        private float _dpi;
        private float _mm;
        private float _trai;
        private float _rong;
        private float _tren;
        private float _duoi;
        private bool _daDo;

        public MayIn(List<Lenh> lenh, string tenFile, ThongTinTiem tiem)
        {
            _lenh = lenh;
            _tiem = tiem ?? new ThongTinTiem();

            _sf.Trimming = StringTrimming.None;

            _doc.DocumentName = tenFile;
            _doc.PrintController = new StandardPrintController();
            _doc.OriginAtMargins = false;
            _doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
            _doc.PrintPage += VeTrang;
        }

        public void In() => _doc.Print();

        private float Pt(CoChu co)
        {
            var pt = co switch
            {
                CoChu.Nho => 7.4f,
                CoChu.Thuong => 8.8f,
                CoChu.Vua => 10f,
                CoChu.Lon => 11.6f,
                _ => 15f
            };

            var kho = _tiem.KhoGiayHienThi;
            if (kho == ThongTinTiem.KhoGiay58)
                pt *= 0.88f;
            else if (kho == ThongTinTiem.KhoGiayA4)
                pt *= 1.2f;

            return pt;
        }

        private Font LayFont(CoChu co, KieuChu kieu)
        {
            var pt = Pt(co);
            var key = pt.ToString("0.##", CultureInfo.InvariantCulture) + "|" + kieu;

            if (_fonts.TryGetValue(key, out var f))
                return f;

            var style = kieu switch
            {
                KieuChu.Dam => FontStyle.Bold,
                KieuChu.Nghieng => FontStyle.Italic,
                KieuChu.DamNghieng => FontStyle.Bold | FontStyle.Italic,
                _ => FontStyle.Regular
            };

            f = new Font("Arial", pt, style, GraphicsUnit.Point);
            _fonts[key] = f;
            return f;
        }

        private Image? LayAnh(string duongDan)
        {
            if (_anh.TryGetValue(duongDan, out var img))
                return img;

            try
            {
                var bytes = File.ReadAllBytes(duongDan);
                using var ms = new MemoryStream(bytes);
                img = Image.FromStream(ms);
            }
            catch
            {
                img = null;
            }

            _anh[duongDan] = img;
            return img;
        }

        private void VeTrang(object? sender, PrintPageEventArgs e)
        {
            var g = e.Graphics!;

            g.PageUnit = GraphicsUnit.Pixel;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            g.SmoothingMode = SmoothingMode.None;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            var v = g.VisibleClipBounds;

            _dpi = g.DpiX > 0 ? g.DpiX : 203f;
            _mm = _dpi / 25.4f;

            if (!_daDo)
            {
                _trai = Tron(v.X + _mm * 2f);
                _rong = Tron(v.Width - _mm * 4f);
                _tren = Tron(v.Y + _mm * 1.5f);
                _duoi = Tron(v.Y + v.Height - _mm * 2f);
                _y = _tren;
                _daDo = true;
            }

            while (_i < _lenh.Count)
            {
                var l = _lenh[_i];
                var cao = DoCao(g, l);

                if (_y > _tren && _y + cao > _duoi)
                {
                    e.HasMorePages = true;
                    _y = _tren;
                    return;
                }

                Ve(g, l, _y);
                _y += cao;
                _i++;
            }

            e.HasMorePages = false;
        }

        private static float Tron(float x) => (float)Math.Round(x);

        private float DoCaoChu(Graphics g, string text, Font f, float rong)
        {
            var sz = g.MeasureString(text, f, (int)Math.Max(10, Math.Floor(rong)), _sf);
            return (float)Math.Ceiling(sz.Height);
        }

        private float DoCao(Graphics g, Lenh l)
        {
            switch (l)
            {
                case DongChu dc:
                {
                    var f = LayFont(dc.Co, dc.Kieu);
                    return DoCaoChu(g, dc.Text, f, _rong) + dc.SauMm * _mm;
                }
                case DongCap cap:
                {
                    var f = LayFont(cap.Co, cap.Kieu);
                    var rongNhan = _rong * 0.46f;
                    var rongGia = _rong - rongNhan;
                    var h = Math.Max(DoCaoChu(g, cap.Nhan, f, rongNhan),
                        DoCaoChu(g, cap.GiaTri, f, rongGia));
                    return h + cap.SauMm * _mm;
                }
                case DuongKe dk:
                    return dk.SauMm * _mm;
                case DongBang b:
                    return DoCaoBang(g, b) + b.SauMm * _mm;
                case DongAnh a:
                    return a.CaoMm * _mm + a.SauMm * _mm;
                default:
                    return 0;
            }
        }

        private float[] CotX(DongBang b, float x0, float rong)
        {
            var xs = new float[b.TiLe.Length + 1];
            xs[0] = x0;
            var luy = 0f;

            for (var i = 0; i < b.TiLe.Length; i++)
            {
                luy += b.TiLe[i];
                xs[i + 1] = x0 + rong * (luy / Math.Max(0.0001f, b.TiLe.Sum()));
            }

            return xs;
        }

        private float DoCaoBang(Graphics g, DongBang b)
        {
            var f = LayFont(CoChu.Thuong, b.Dam ? KieuChu.Dam : KieuChu.Thuong);
            var xs = CotX(b, _trai, _rong);
            var cao = 0f;

            for (var i = 0; i < b.O.Length && i + 1 < xs.Length; i++)
            {
                var rongO = xs[i + 1] - xs[i] - 1.4f;
                var h = DoCaoChu(g, b.O[i], f, rongO);
                if (h > cao)
                    cao = h;
            }

            return cao + 2f * _mm;
        }

        private void Ve(Graphics g, Lenh l, float y)
        {
            using var den = new SolidBrush(Color.Black);

            switch (l)
            {
                case DongChu dc:
                {
                    var f = LayFont(dc.Co, dc.Kieu);
                    var h = DoCaoChu(g, dc.Text, f, _rong);
                    using var fmt = new StringFormat(_sf)
                    {
                        Alignment = dc.Can switch
                        {
                            CanLe.Giua => StringAlignment.Center,
                            CanLe.Phai => StringAlignment.Far,
                            _ => StringAlignment.Near
                        }
                    };

                    g.DrawString(dc.Text, f, den, new RectangleF(_trai, y, _rong, h + 2), fmt);
                    break;
                }
                case DongCap cap:
                {
                    var f = LayFont(cap.Co, cap.Kieu);
                    var rongNhan = _rong * 0.46f;
                    var rongGia = _rong - rongNhan;

                    using var fmtTrai = new StringFormat(_sf) { Alignment = StringAlignment.Near };
                    using var fmtPhai = new StringFormat(_sf) { Alignment = StringAlignment.Far };

                    g.DrawString(cap.Nhan, f, den,
                        new RectangleF(_trai, y, rongNhan, DoCaoChu(g, cap.Nhan, f, rongNhan) + 2), fmtTrai);
                    g.DrawString(cap.GiaTri, f, den,
                        new RectangleF(_trai + rongNhan, y, rongGia, DoCaoChu(g, cap.GiaTri, f, rongGia) + 2),
                        fmtPhai);
                    break;
                }
                case DuongKe dk:
                {
                    var yKe = Tron(y + dk.SauMm * _mm / 2f);
                    using var but = new Pen(Color.Black, Math.Max(1f, _mm * 0.18f))
                    {
                        DashStyle = DashStyle.Dash
                    };
                    g.DrawLine(but, _trai, yKe, _trai + _rong, yKe);
                    break;
                }
                case DongBang b:
                {
                    var f = LayFont(CoChu.Thuong, b.Dam ? KieuChu.Dam : KieuChu.Thuong);
                    var xs = CotX(b, _trai, _rong);
                    var caoBang = DoCaoBang(g, b);
                    var padY = _mm * 0.9f;

                    for (var i = 0; i < b.O.Length && i + 1 < xs.Length; i++)
                    {
                        var can = i < b.Can.Length ? b.Can[i] : CanLe.Trai;
                        var rongO = xs[i + 1] - xs[i] - 1.4f;

                        using var fmt = new StringFormat(_sf)
                        {
                            Alignment = can switch
                            {
                                CanLe.Giua => StringAlignment.Center,
                                CanLe.Phai => StringAlignment.Far,
                                _ => StringAlignment.Near
                            }
                        };

                        g.DrawString(b.O[i], f, den,
                            new RectangleF(xs[i] + 0.7f, y + padY, rongO,
                                DoCaoChu(g, b.O[i], f, rongO) + 2), fmt);
                    }

                    if (b.KeDuoi)
                    {
                        var yKe = Tron(y + caoBang);
                        using var but = new Pen(Color.Black, Math.Max(1f, _mm * 0.14f));
                        g.DrawLine(but, _trai, yKe, _trai + _rong, yKe);
                    }

                    break;
                }
                case DongAnh a:
                {
                    var img = LayAnh(a.DuongDan);

                    if (img is null)
                        break;

                    var rongMax = Math.Min(a.RongMm * _mm, _rong);
                    var caoMax = a.CaoMm * _mm;

                    var tiLe = Math.Min(rongMax / img.Width, caoMax / img.Height);
                    var rong = img.Width * tiLe;
                    var cao = img.Height * tiLe;

                    var x = a.Can switch
                    {
                        CanLe.Giua => _trai + (_rong - rong) / 2f,
                        CanLe.Phai => _trai + _rong - rong,
                        _ => _trai
                    };

                    g.DrawImage(img, x, y, rong, cao);
                    break;
                }
            }
        }

        public void Dispose()
        {
            foreach (var f in _fonts.Values)
                f.Dispose();

            foreach (var img in _anh.Values)
                img?.Dispose();

            _doc.Dispose();
            _sf.Dispose();
        }
    }
}
