using KoppaSubnautica.Services;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace KoppaSubnautica.Views;


// Bug 01
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Title = "Koppa - Subnautica Launcher";
        Width = 600;
        Height = 320;

        var nutChonFolder = new Button { Content = "Chọn thư mục game" };
        var nutChay = new Button { Content = "Launch" };
        var trangThai = new TextBlock { Text = "Chưa chọn thư mục" };
        var nutSetting = new Button { Content = "Settings" };

        var launcherService = new KhoiChayGame();
        //var kiemTraPathGame = new KiemTraPathGame();
        //Dev
        //nutChonFolder.Click += (_, _) =>
        //{
            
        //    kiemTraPathGame.PathFolderGame = kiemTraPathGame.ChonThuMuc();
        //    trangThai.Text = "Đang chọn thư mục...";
        //    bool KQ = kiemTraPathGame.CoHopLe(kiemTraPathGame.PathFolderGame, out string errorMessage);
        //    if (!KQ)
        //    {
        //        MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        //        trangThai.Text = "Đường dẫn không hợp lệ.";
        //    }
        //    else
        //    {
        //        kiemTraPathGame.PathFolderGame = kiemTraPathGame.PathFolderGame;
        //        kiemTraPathGame.PathFileGame = System.IO.Path.Combine(kiemTraPathGame.PathFolderGame, KiemTraPathGame.NameFileGame);
        //        trangThai.Text = $"Đã chọn thư mục: {kiemTraPathGame.PathFolderGame}";
        //    }
            
        //};

        // Launch
        //string PathFileGame = MainPathFolderGame;
        //nutChay.Click += (_, _) =>
        //{
        //    bool KQ = launcherService.KhoiChay(kiemTraPathGame.PathFileGame, out string errorMessage);
        //    trangThai.Text = "Đang kiểm tra game...";
        //    if (!KQ)
        //    {
        //        MessageBox.Show(errorMessage, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        //        trangThai.Text = "Lỗi khi khởi chạy game.";
        //    }
        //    else
        //    {
        //        trangThai.Text = "Game đang chạy...";
        //    }
        //};

        // Settings
        nutSetting.Click += (_, _) =>
        {
            var settingWindow = new SettingWindow();
            settingWindow.ShowDialog();
        };
        var khung = new StackPanel();
        khung.Children.Add(nutChonFolder);
        khung.Children.Add(nutChay);
        khung.Children.Add(trangThai);
        khung.Children.Add(nutSetting);

        Content = khung;
    }
}