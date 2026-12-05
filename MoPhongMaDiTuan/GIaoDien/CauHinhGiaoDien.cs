using System;
using System.Collections.Generic;
using System.Text;

namespace MoPhongMaDiTuan.GiaoDien
{
    // Tập trung toàn bộ thông số hiển thị & bố cục để chỉnh nhanh tại 1 chỗ
    public static class CauHinhGiaoDien
    {
        // 1. Bàn cờ & Bố cục
        public static int KichThuocMacDinh = 8;          // Kích thước N mặc định khi vừa mở app (từ 3 đến KichThuocToiDa)
        public static int KichThuocToiDa = 20;           // Giới hạn N tối đa có thể nhập trên ô số
        public static int TocDoMacDinh = 4;              // Mức tốc độ mặc định khi mở app (1 đến 10)
        public static bool BangDieuKhienBenTrai = false; // false = bảng nút bên phải, true = chuyển sang bên trái

        // 2. Hiển thị quân Mã & Số thứ tự trên ô cờ
        public static string BieuTuongQuanMa = "♞";      // Có thể đổi thành "♘" hoặc "M"
        public static bool DanhSoTuMot = true;          // false = đánh số từ 0..63, true = đánh số từ 1..64
        public static bool CanGiuaSo = false;            // false = số ở góc trên trái ô, true = số nằm chính giữa ô

        // 3. Đường nối các bước đi
        public static bool HienDuongNoi = true;          // true = vẽ đường nối, false = ẩn đường nối
        public static int DoDamDuongNoi = 170;           // Độ đậm đường nối (0 = mờ hẳn, 255 = đậm đặc nhất)
    }
}
