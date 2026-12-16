using System;
using System.Windows.Markup;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PRACTIC.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage() { InitializeComponent(); }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var login = TBoxLogin.Text.Trim();
            var user = App.Context.User.FirstOrDefault(u => u.Login == login && u.Password == PBoxPassword.Password);
            if (user != null)
            {
                App.CurrentUser = user; // Сохраняем сессию

                // Проверяем роль
                if (user.RoleId == 1) // Администратор
                {
                    NavigationService.Navigate(new AdminPage());
                }
                else // Родитель
                {
                    NavigationService.Navigate(new ClubsPage());
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegistrationPage());
        }
    }
}
