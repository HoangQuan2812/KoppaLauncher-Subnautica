using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using KoppaSubnautica.Services;
using Microsoft.Win32;
//using KoppaSubnautica.Models;


namespace KoppaSubnautica.Views
{
    /// <summary>
    /// Interaction logic for SettingWindow.xaml
    /// </summary>
    public partial class SettingWindow : Window
    {
        public SettingWindow()
        {
            InitializeComponent();
            Title = "Settings";
            Width = 600;
            Height = 320;

            var nutChonFolderSN = new Button { Content = "Chọn thư mục game Subnautica" };
            var nutChonFolderBZ = new Button { Content = "Chọn thư mục game Subnautica: Below Zero" };
            var trangThai = new TextBlock { Text = "Chưa chọn thư mục" };
            // Dev
            var nutLuuJson = new Button { Content = "Lưu cấu hình JSON" };


            var launcherService = new KhoiChayGame();
            var gamePathService = new GamePathService();
            //Dev
            //var XuLiJsonService = new XuLiJson();
            //Chọn thư mục game Subnautica
            nutChonFolderSN.Click += (_, _) =>
            {

                gamePathService.PathFolderGame = gamePathService.GetPathFolderGame();
                trangThai.Text = "Đang chọn thư mục...";
                bool KQ = gamePathService.KiemTraPathFolder(gamePathService.PathFolderGame, "SN" , out string errorMessage);
                if (!KQ)
                {
                    MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    trangThai.Text = "Đường dẫn không hợp lệ.";
                }
                else
                {
                    gamePathService.PathFolderGame = gamePathService.PathFolderGame;
                    gamePathService.PathFileGame = System.IO.Path.Combine(gamePathService.PathFolderGame, gamePathService.NameFileGame);
                    trangThai.Text = $"Đã chọn thư mục: {gamePathService.PathFolderGame}";
                }

            };
            // Chon thư mục game Subnautica: Below Zero
            nutChonFolderBZ.Click += (_, _) =>
            {

                gamePathService.PathFolderGame = gamePathService.GetPathFolderGame();
                trangThai.Text = "Đang chọn thư mục...";
                bool KQ = gamePathService.KiemTraPathFolder(gamePathService.PathFolderGame, "BZ", out string errorMessage);
                if (!KQ)
                {
                    MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    trangThai.Text = "Đường dẫn không hợp lệ.";
                }
                else
                {
                    gamePathService.PathFolderGame = gamePathService.PathFolderGame;
                    gamePathService.PathFileGame = System.IO.Path.Combine(gamePathService.PathFolderGame, gamePathService.NameFileGame);
                    trangThai.Text = $"Đã chọn thư mục: {gamePathService.PathFolderGame}";
                }

            };

            //Dev
            //nutLuuJson.Click += (_, _) =>
            //{
            //    var profile = new XuLiJson()
            //    {
            //        Name = XuLiJson.TenGame(XuLiJsonService),
            //        PathFolderGame = kiemTraPathGame.PathFolderGame,
            //        PathFileGame = kiemTraPathGame.PathFileGame,
            //        LastPlayed = DateTime.Now
            //    };

            //    var filePath = XuLiJson.LayPath(XuLiJsonService);
            //    XuLiJson.LuuCauHinh(XuLiJsonService, filePath);
            //};

            var khung = new StackPanel();
            khung.Children.Add(nutChonFolderSN);
            khung.Children.Add(nutChonFolderBZ);
            khung.Children.Add(trangThai);
            //Dev
            khung.Children.Add(nutLuuJson);
            Content = khung;
        }
        
    }
}
