using MiniHRM.Data;
using System.Windows;

namespace MiniHRM
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Khởi tạo Database
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }
        }
    }
}