using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MiniHRM.Core;
using MiniHRM.Data;
using MiniHRM.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace MiniHRM.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        // Danh sách nhân viên hiển thị lên giao diện
        [ObservableProperty]
        private ObservableCollection<Employee> employees = new();

        // Biến lưu nhân viên đang được click chọn trên bảng
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))] // Báo cho nút Xóa biết để bật/tắt
        private Employee? selectedEmployee;

        // Biến lưu nội dung ô tìm kiếm
        [ObservableProperty]
        private string searchText = string.Empty;

        public MainViewModel()
        {
            _context = new AppDbContext();
            LoadData(); // Vừa mở form lên là tải dữ liệu ngay
        }

        // Hàm lấy dữ liệu từ Database và áp dụng bộ lọc
        public void LoadData()
        {
            // DÒNG CODE QUAN TRỌNG: 
            // Xóa bộ nhớ đệm để ép Entity Framework phải đọc dữ liệu mới nhất từ Database
            _context.ChangeTracker.Clear();

            var query = _context.Employees.AsQueryable();

            // Nếu ô tìm kiếm có chữ, thì lọc theo tên hoặc số điện thoại
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(e => e.FullName.Contains(SearchText) || e.Phone.Contains(SearchText));
            }

            // Đưa dữ liệu vào danh sách hiển thị
            Employees = new ObservableCollection<Employee>(query.ToList());
        }

        // Hàm này tự động chạy mỗi khi bạn gõ chữ vào ô SearchText
        partial void OnSearchTextChanged(string value)
        {
            LoadData();
        }

        // --- Lệnh XÓA ---
        [RelayCommand(CanExecute = nameof(CanDelete))]
        private void Delete()
        {
            if (SelectedEmployee != null)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa nhân viên {SelectedEmployee.FullName}?",
                                             "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Employees.Remove(SelectedEmployee);
                    _context.SaveChanges();
                    LoadData(); // Tải lại bảng sau khi xóa
                }
            }
        }

        // Điều kiện để nút Xóa sáng lên: Phải chọn 1 dòng VÀ phải là Admin
        private bool CanDelete()
        {
            return SelectedEmployee != null && CurrentSession.IsAdmin;
        }

        // --- Lệnh THÊM MỚI ---
        [RelayCommand]
        private void Add()
        {
            // Mở cửa sổ EmployeeWindow lên
            var window = new Views.EmployeeWindow(); // Bỏ chữ Views. đi nếu bạn không dùng thư mục Views

            // ShowDialog() sẽ làm ứng dụng chờ cho đến khi cửa sổ này đóng lại
            if (window.ShowDialog() == true)
            {
                // Nếu lưu thành công, tải lại danh sách trên bảng
                LoadData();
            }
        }

        // --- Lệnh SỬA ---
        [RelayCommand]
        private void Edit()
        {
            if (SelectedEmployee != null)
            {
                // Mở cửa sổ lên và "gửi" dữ liệu nhân viên đang chọn sang đó
                var window = new Views.EmployeeWindow(SelectedEmployee);

                if (window.ShowDialog() == true)
                {
                    // Tải lại bảng sau khi cập nhật xong
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng click chọn một nhân viên trên bảng để sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}