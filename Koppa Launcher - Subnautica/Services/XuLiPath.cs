using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KoppaSubnautica.Services
{

    public class KiemTraPathGame
    {
        public string PathFolderGame { get; set; } = string.Empty;
        public string PathFileGame { get; set; } = string.Empty;
        public const string NameFileGame = "Subnautica.exe";

        // Chọn thư mục game
        public string ChonThuMuc(string TieuDe = "Chọn thư mục game")
        {
            var dialog = new OpenFolderDialog
            {
                Title = TieuDe
            };
            return dialog.ShowDialog() == true ? dialog.FolderName : string.Empty;
        }

        // Kiểm tra xem đường dẫn thư mục và tệp tin có hợp lệ không
        public bool CoHopLe(string PathFolderGame, out string errorMessage)
        {
            if (!Directory.Exists(PathFolderGame))
            {
                errorMessage = $"Đường dẫn thư mục game không hợp lệ hoặc lỗi: {PathFolderGame}";
                return false;
            }

            // Lấy PathFileGame
            string exeFile = Path.Combine(PathFolderGame, NameFileGame);
            if (!File.Exists(exeFile))
            {
                errorMessage = $"Không tìm thấy {NameFileGame} hoặc lỗi trong thư mục: {PathFolderGame}";
                return false;
            }


            
            errorMessage = string.Empty;
            return true;
        }
    }
}