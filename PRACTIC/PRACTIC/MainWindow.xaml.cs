using PRACTIC.Pages;
using System.Windows;
using System.Windows.Navigation;

namespace PRACTIC
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FrameMain.Navigate(new ClubsPage());
        }

        private void BtnClubs_Click(object sender, RoutedEventArgs e)
        {
            FrameMain.Navigate(new ClubsPage());
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            FrameMain.Navigate(new ProfilePage());
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            FrameMain.Navigate(new LoginPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (FrameMain.CanGoBack)
            {
                FrameMain.GoBack();
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            FrameMain.Navigate(new LoginPage());
        }

        private void FrameMain_Navigated(object sender, NavigationEventArgs e)
        {
            bool isAuthenticated = App.CurrentUser != null;
            bool isLoginPage = e.Content is LoginPage;
            bool showNavigation = isAuthenticated && !isLoginPage;
            bool isAdminPage = e.Content is AdminPage;

            NavigationPanel.Visibility = showNavigation ? Visibility.Visible : Visibility.Collapsed;
            NavigationColumn.Width = showNavigation ? new GridLength(125) : new GridLength(0);

            BtnClubs.Visibility = showNavigation && !isAdminPage ? Visibility.Visible : Visibility.Collapsed;
            BtnProfile.Visibility = showNavigation && !isAdminPage ? Visibility.Visible : Visibility.Collapsed;
            BtnLogout.Visibility = showNavigation ? Visibility.Visible : Visibility.Collapsed;
            BtnBack.Visibility = FrameMain.CanGoBack && !isLoginPage ? Visibility.Visible : Visibility.Collapsed;
            BtnLogin.Visibility = isAuthenticated ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
