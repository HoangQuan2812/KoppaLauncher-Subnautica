using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;

namespace KoppaSubnautica.Services
{
    internal class GamePathService
    {
        // Thuộc tính
        public string PathFolderGame { get; set; } = string.Empty;
        public string PathFileGame { get; set; } = string.Empty;
        public string NameFileGame { get; private set; } = string.Empty;
        // Hằng số và biến
        public const string BZNameFileGame = "BZ";
        public const string SNNameFileGame = "SN";

            // Biến ẩn lưu tên game
        private string GameName = string.Empty;
        // Hàm lấy đường dẫn thư mục game
        public string GetPathFolderGame(string TieuDe = "Chọn thư mục game")
        {
            var dialog = new OpenFolderDialog
            {
                Title = TieuDe
            };
            return dialog.ShowDialog() == true ? dialog.FolderName : string.Empty;
        }



        public bool KiemTraPathFolder(string pathFolderGame, string Name, out string errorMessage)
        {
            // Lấy tên Game
            if (Name == BZNameFileGame)
            {
                //GameName = "SubnauticaZero.exe";
                NameFileGame = "SubnauticaZero.exe";
            }
            else if (Name == SNNameFileGame)
            {
                //GameName = "Subnautica.exe";
                NameFileGame = "Subnautica.exe";
            }
            else
            {
                errorMessage = "Tên game không hợp lệ.";
                return false;
            }


            // Kiểm tra xem đường dẫn thư mục và có hợp lệ không
            if (!System.IO.Directory.Exists(pathFolderGame))
            {
                errorMessage = $"Đường dẫn thư mục game không hợp lệ hoặc lỗi: {pathFolderGame}";
                return false;
            }
            // Lấy PathFileGame
            string exeFile = System.IO.Path.Combine(pathFolderGame, NameFileGame);

            if (!System.IO.File.Exists(exeFile))
            {
                errorMessage = $"Không tìm thấy {NameFileGame} hoặc lỗi trong thư mục: {pathFolderGame}";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}
