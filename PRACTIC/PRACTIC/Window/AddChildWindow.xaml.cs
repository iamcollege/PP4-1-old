using PRACTIC.Entities;
using System;
using System.Windows;

namespace PRACTIC.Windows
{
    public partial class AddChildWindow : Window
    {
        public AddChildWindow() => InitializeComponent();

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBoxFullName.Text) || DPickerBirthDate.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля."); return;
            }

            var birthDate = DPickerBirthDate.SelectedDate.Value.Date;
            var today = DateTime.Today;
            if (birthDate > today.AddYears(-3) || birthDate < today.AddYears(-18))
            {
                MessageBox.Show("Возраст ребёнка должен быть от 3 до 18 лет.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var child = new Child
            {
                UserId = App.CurrentUser.Id,
                FullName = TBoxFullName.Text.Trim(),
                BirthDate = birthDate
            };

            try
            {
                App.Context.Child.Add(child);
                App.Context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить данные ребёнка: {ex.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}