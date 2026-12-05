using System.Drawing;

namespace MoPhongMaDiTuan.GiaoDien
{
    // Bảng màu của bàn cờ. Muốn đổi màu nào, chỉ sửa tên màu ở dòng đó.
    // Tên màu dùng được: White, Black, Navy, Gold, LimeGreen, Red, DarkGreen, Blue, Orange, ...
    public static class BangMau
    {
        // Ô bàn cờ
        public static readonly Color OSang = Color.White;       // ô sáng: trắng
        public static readonly Color OToi = Color.Navy;         // ô tối: xanh đen
        public static readonly Color OVien = Color.Black;       // đường kẻ giữa các ô: đen

        // Trạng thái của ô
        public static readonly Color OQuanMa = Color.Gold;      // ô quân Mã đang đứng: vàng
        public static readonly Color ODaDi = Color.LimeGreen;   // ô đã đi qua: xanh lá
        public static readonly Color OQuayLui = Color.Red;      // ô vừa quay lui: đỏ

        // Chữ và đường đi
        public static readonly Color ChuSo = Color.DarkGreen;   // số thứ tự bước
        public static readonly Color QuanMa = Color.Black;      // hình quân Mã ♞
        public static readonly Color DuongDi = Color.Black;     // đường nối các bước (độ trong suốt chỉnh trong BoardView)
    }
}
