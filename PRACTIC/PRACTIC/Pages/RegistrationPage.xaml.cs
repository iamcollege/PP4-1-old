using PRACTIC.Entities;
using System.Linq;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;

namespace PRACTIC.Pages
{
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var login = TBoxLogin.Text.Trim();
            var password = PBoxPassword.Password;
            var fullName = TBoxFullName.Text.Trim();
            var email = TBoxEmail.Text.Trim();

            // Валидация
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            if (password != PBoxPasswordRepeat.Password)
            {
                ShowError("Пароли не совпадают.");
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowError("Введите ФИО.");
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Введите email.");
                return;
            }

            try
            {
                var mailAddress = new MailAddress(email);
                if (!string.Equals(mailAddress.Address, email, System.StringComparison.OrdinalIgnoreCase))
                {
                    ShowError("Введите корректный email.");
                    return;
                }
            }
            catch (System.FormatException)
            {
                ShowError("Введите корректный email.");
                return;
            }

            // Проверка на существующий логин
            if (App.Context.User.Any(u => u.Login == login))
            {
                ShowError("Пользователь с таким логином уже зарегистрирован.");
                return;
            }

            // Все новые пользователи получают роль Родителя (RoleId = 2)
            var user = new User
            {
                Login = login,
                Password = password,
                FullName = fullName,
                Email = email,
                RoleId = 2 // Жестко задаем роль Родителя
            };

            try
            {
                App.Context.User.Add(user);
                App.Context.SaveChanges();
            }
            catch (System.Exception ex)
            {
                ShowError($"Не удалось завершить регистрацию: {ex.Message}");
                return;
            }

            MessageBox.Show("Регистрация прошла успешно. Теперь войдите в систему.",
                "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

            NavigationService.Navigate(new LoginPage());
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}