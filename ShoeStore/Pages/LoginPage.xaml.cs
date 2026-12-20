using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStore.Other;

namespace ShoeStore.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Logo.Source = MainWindow.LoadImage("IconTransparent.png");
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            if (login.Length == 0 || PasswordBoxInput.Password.Length == 0)
            {
                MessageBox.Show("Заполните логин и пароль.", "Вход", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Сравнение в двоичном виде учитывает регистр и пробелы пароля в учебной базе.
                const string sql = @"SELECT u.FullName, r.RoleName
                    FROM dbo.Users u JOIN dbo.Roles r ON u.RoleID = r.RoleID
                    WHERE u.[Login] = @p0
                    AND CONVERT(varbinary(300), u.[Password]) = CONVERT(varbinary(300), @p1)
                    AND DATALENGTH(u.[Password]) = DATALENGTH(@p1)";
                var account = Core.Context.Database.SqlQuery<Account>(sql, login, PasswordBoxInput.Password).SingleOrDefault();
                PasswordBoxInput.Clear();
                if (account == null)
                {
                    MessageBox.Show("Проверьте логин, пароль и раскладку клавиатуры.", "Ошибка входа",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                OpenCatalog(account.FullName, account.RoleName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show("Проверьте доступность SQL Server и подключение к ShoeStore в App.config.",
                    "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            OpenCatalog("Гость", "Гость");
        }

        private void OpenCatalog(string fullName, string role)
        {
            Store.Role = role;
            var window = (MainWindow)Window.GetWindow(this);
            window.ShowPage(new CatalogPage(fullName, role));
        }

        public sealed class Account
        {
            public string FullName { get; set; }
            public string RoleName { get; set; }
        }
    }
}
