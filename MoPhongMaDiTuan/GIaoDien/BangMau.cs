using System.Drawing;

namespace MoPhongMaDiTuan.GiaoDien
{
    public static class BangMau
    {
        
        public static int CheDoMau = 2;

        
        public static Color OSang => CheDoMau switch
        {
            1 => Color.AntiqueWhite, 
            2 => Color.White,        
            _ => Color.White         
        };

        
        public static Color OToi => CheDoMau switch
        {
            1 => Color.Peru,         
            2 => Color.DimGray,     
            _ => Color.Navy          
        };

        // Đường kẻ viền giữa các ô
        public static readonly Color OVien = Color.Black;

        // Màu trạng thái các ô
        public static readonly Color OQuanMa = Color.Gold;      
        public static readonly Color ODaDi = Color.LimeGreen;   
        public static readonly Color OQuayLui = Color.Red;      

        // Màu chữ, quân Mã và đường nối
        public static readonly Color ChuSo = Color.DarkGreen;   
        public static readonly Color QuanMa = Color.Black;      
        public static readonly Color DuongDi = Color.Black;     
    }
}