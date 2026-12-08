using System.Diagnostics;
using System.IO;
//using KoppaSubnautica.Models;
using System.Windows;
using System;
using Microsoft.Win32;

namespace KoppaSubnautica.Services;




    //Chạy game
    public class KhoiChayGame
    {
        // Kiểm điều kiện 2
        public bool KhoiChay(string pathFileGame, out string errorMessage)
        {
            if (!File.Exists(pathFileGame))
        {
            errorMessage = $"Không tìm thấy tệp tin game: {pathFileGame}";
            return false;
        }
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = pathFileGame,
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(pathFileGame) ?? string.Empty
                };


                // Khởi chạy game
                Process.Start(startInfo);
                errorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                errorMessage = $"Lỗi khi khởi chạy game: {ex.Message}";
            }
            return true;
        }

    }

