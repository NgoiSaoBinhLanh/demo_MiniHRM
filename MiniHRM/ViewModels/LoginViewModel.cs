using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHRM.Data;
using MiniHRM.Core;
using System.Linq;
using System.Windows;

namespace MiniHRM.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [RelayCommand]
        private void Login(Window currentWindow)
        {
            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password);

            if (user != null)
            {
                // Lưu session
                CurrentSession.LoggedInUser = user;

                // Mở MainWindow và đóng cửa sổ đăng nhập
                var mainWindow = new MainWindow();
                mainWindow.Show();
                currentWindow.Close();
            }
            else
            {
                ErrorMessage = "Sai tài khoản hoặc mật khẩu!";
            }
        }
    }
}