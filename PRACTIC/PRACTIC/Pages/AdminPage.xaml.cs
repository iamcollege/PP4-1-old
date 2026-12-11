using PRACTIC.Entities;
using PRACTIC.Windows;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PRACTIC.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadClubs();
        }

        private void LoadClubs()
        {
            // Обновляем список кружков в таблице
            GridClubs.ItemsSource = App.Context.Club.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditClubWindow();
            if (window.ShowDialog() == true) LoadClubs();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (GridClubs.SelectedItem is Club selectedClub)
            {
                var window = new EditClubWindow(selectedClub);
                if (window.ShowDialog() == true) LoadClubs();
            }
            else
            {
                MessageBox.Show("Выберите кружок для редактирования.");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridClubs.SelectedItem is Club selectedClub)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить кружок \"{selectedClub.Name}\"?",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    App.Context.Club.Remove(selectedClub);
                    App.Context.SaveChanges();
                    LoadClubs();
                }
            }
            else
            {
                MessageBox.Show("Выберите кружок для удаления.");
            }
        }
    }
}