using PRACTIC.Entities;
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

            var child = new Child
            {
                UserId = App.CurrentUser.Id,
                FullName = TBoxFullName.Text.Trim(),
                BirthDate = DPickerBirthDate.SelectedDate.Value
            };

            App.Context.Child.Add(child);
            App.Context.SaveChanges();
            DialogResult = true;
        }
    }
}