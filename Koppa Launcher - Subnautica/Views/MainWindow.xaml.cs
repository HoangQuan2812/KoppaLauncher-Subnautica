using KoppaSubnautica.Services;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace KoppaSubnautica;


// Bug
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Title = "Koppa - Subnautica Launcher";
        Width = 600;
        Height = 320;

        var nutChonFile = new Button { Content = "Chọn thư mục game" };
        var nutChay = new Button { Content = "Launch" };
        var trangThai = new TextBlock { Text = "Chưa chọn thư mục" };

        var launcherService = new KhoiChayGame();
        var kiemTraPathGame = new KiemTraPathGame();
        nutChonFile.Click += (_, _) =>
        {
            string MainPathFolderGame = kiemTraPathGame.ChonThuMuc();
            kiemTraPathGame.PathFolderGame = MainPathFolderGame;
            trangThai.Text = "Đang chọn thư mục...";
            bool KQ = kiemTraPathGame.CoHopLe(MainPathFolderGame, out string errorMessage);
            if (!KQ)
            {
                MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                trangThai.Text = "Đường dẫn không hợp lệ.";
            }
            else
            {
                kiemTraPathGame.PathFolderGame = MainPathFolderGame;
                kiemTraPathGame.PathFileGame = System.IO.Path.Combine(MainPathFolderGame, KiemTraPathGame.NameFileGame);
                trangThai.Text = $"Đã chọn thư mục: {MainPathFolderGame}";
            }
            
        };

        // Launch
        //string PathFileGame = MainPathFolderGame;
        nutChay.Click += (_, _) =>
        {
            bool KQ = launcherService.KhoiChay(kiemTraPathGame.PathFileGame, out string errorMessage);
            trangThai.Text = "Đang kiểm tra game...";
            if (!KQ)
            {
                MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                trangThai.Text = "Lỗi khi khởi chạy game.";
            }
            else
            {
                trangThai.Text = "Game đang chạy...";
            }
        };

        var khung = new StackPanel();
        khung.Children.Add(nutChonFile);
        khung.Children.Add(nutChay);
        khung.Children.Add(trangThai);

        Content = khung;
    }
}