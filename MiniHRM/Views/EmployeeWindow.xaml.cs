using System.Windows;
using MiniHRM.Data;
using MiniHRM.Models;

namespace MiniHRM.Views // Sửa lại thành MiniHRM nếu bạn để file ở ngoài cùng
{
    public partial class EmployeeWindow : Window
    {
        // Biến này dùng để nhớ xem chúng ta đang Sửa ai. Nếu là null thì nghĩa là Thêm mới.
        private readonly Employee? _employeeToEdit;

        // 1. Constructor dùng cho chức năng THÊM MỚI
        public EmployeeWindow()
        {
            InitializeComponent();
        }

        // 2. Constructor dùng cho chức năng SỬA
        public EmployeeWindow(Employee employee)
        {
            InitializeComponent();
            _employeeToEdit = employee;

            // Đổ dữ liệu của nhân viên cũ lên các ô nhập liệu
            txtFullName.Text = employee.FullName;
            txtEmail.Text = employee.Email;
            txtPhone.Text = employee.Phone;
            cmbDepartment.Text = employee.Department;
            cmbStatus.Text = employee.Status;
        }

        // Xử lý khi bấm nút "Lưu lại"
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra xem đã nhập tên chưa
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ và tên!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (_employeeToEdit == null)
            {
                // TRƯỜNG HỢP: THÊM MỚI
                var newEmp = new Employee
                {
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Department = cmbDepartment.Text,
                    Status = cmbStatus.Text
                };
                db.Employees.Add(newEmp);
            }
            else
            {
                // TRƯỜNG HỢP: CẬP NHẬT (SỬA)
                var empInDb = db.Employees.Find(_employeeToEdit.Id);
                if (empInDb != null)
                {
                    empInDb.FullName = txtFullName.Text;
                    empInDb.Email = txtEmail.Text;
                    empInDb.Phone = txtPhone.Text;
                    empInDb.Department = cmbDepartment.Text;
                    empInDb.Status = cmbStatus.Text;
                }
            }

            // Lưu vào Database
            db.SaveChanges();

            // Đóng cửa sổ và báo cho màn hình chính biết là đã Lưu thành công
            this.DialogResult = true;
        }

        // Xử lý khi bấm nút "Hủy bỏ"
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false; // Đóng và không làm gì cả
        }
    }
}