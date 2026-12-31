using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Dapper;
using MySqlConnector;
using ShopHoa.Models;
using ShopHoa.Services;

namespace ShopHoa.Tests;

internal static class XuatCongNoDieuChinhVerifier
{
    public static async Task<int> RunAsync(string maKhachHang, string? outPath = null)
    {
        var config = new DatabaseConfigService().Load();
        var csb = new MySqlConnectionStringBuilder
        {
            Server = config.Server,
            Port = (uint)config.Port,
            Database = config.Database,
            UserID = config.User,
            Password = config.Password,
            SslMode = MySqlSslMode.None,
            CharacterSet = "utf8mb4"
        };
        var cs = csb.ConnectionString;

        await using (var conn = new MySqlConnection(cs))
        {
            await conn.OpenAsync();
            var id = await conn.QueryFirstOrDefaultAsync<uint?>(
                "SELECT id FROM khach_hang WHERE ma_khach_hang=@Ma LIMIT 1;", new { Ma = maKhachHang });
            if (id is null)
            {
                Console.WriteLine($"Không tìm thấy khách hàng {maKhachHang}");
                return 1;
            }

            var service = new BaoCaoCongNoKhachHangService(() => Task.FromResult(new MySqlConnection(cs)));
            var baoCao = (await service.TaiBaoCaoAsync(new[] { id.Value }, new DateTime(2018, 1, 1), new DateTime(2026, 12, 31))).First();

            Console.WriteLine($"KH {baoCao.MaKhachHang} - {baoCao.TenKhachHang}: Nợ đầu kỳ={baoCao.NoDauKy:N0} PS nợ={baoCao.PhatSinhNo:N0} PS có={baoCao.PhatSinhCo:N0} Nợ cuối kỳ={baoCao.NoCuoiKy:N0}");
            foreach (var r in baoCao.GiaoDich)
                Console.WriteLine($"  {(r.ThoiGian?.ToString("dd/MM/yyyy HH:mm:ss") ?? "")} | {r.MaChungTu} | {r.DienGiai} | Nợ={r.GhiNo:N0} | Có={r.GhiCo:N0}");

            using var wb = BaoCaoKhachHangExcel.TaoWorkbookCongNoChiTiet(baoCao, ThongTinTiem.TaoMacDinh(), "Chi nhánh", "Kiểm thử");
            var sheet = wb.Worksheets.First();
            var found = false;
            for (var row = 16; row <= sheet.LastRowUsed()!.RowNumber(); row++)
            {
                if (sheet.Cell(row, 3).Value.ToString().Contains("Điều chỉnh", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Excel dòng {row}: {sheet.Cell(row, 1).Value} | {sheet.Cell(row, 2).Value} | {sheet.Cell(row, 3).Value} | Ghi nợ={sheet.Cell(row, 11).Value} | Ghi có={sheet.Cell(row, 12).Value}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("KHÔNG thấy dòng Điều chỉnh trong Excel.");
                return 2;
            }

            var path = outPath ?? "/tmp/congno-dc-test.xlsx";
            wb.SaveAs(path);
            Console.WriteLine("Đã lưu " + path);
        }
        return 0;
    }
}
