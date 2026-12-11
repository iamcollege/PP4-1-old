using PRACTIC.Windows;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PRACTIC.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            if (App.CurrentUser == null) return;

            TxtParentName.Text = App.CurrentUser.FullName;
            TxtParentEmail.Text = $"Email: {App.CurrentUser.Email}";

            // Дети
            var children = App.Context.Child.Where(c => c.UserId == App.CurrentUser.Id).ToList();
            ListChildren.ItemsSource = children;
            ListChildren.DisplayMemberPath = "FullName";

            // Записи, сгруппированные по детям
            var enrollments = App.Context.Enrollment
                .Where(e => e.Child.UserId == App.CurrentUser.Id)
                .ToList();

            EnrollmentsPanel.Children.Clear();

            foreach (var child in children)
            {
                var childBlock = new Border
                {
                    Background = (Brush)Application.Current.Resources["BrushPrimary"],
                    BorderBrush = (Brush)Application.Current.Resources["BrushSecondary"],
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var childContent = new StackPanel();
                childContent.Children.Add(new TextBlock
                {
                    Text = child.FullName,
                    FontWeight = FontWeights.Bold,
                    Foreground = (Brush)Application.Current.Resources["BrushAccent"],
                    Margin = new Thickness(0, 0, 0, 6)
                });

                var childEnrollments = enrollments.Where(e => e.ChildId == child.Id).ToList();
                if (childEnrollments.Count == 0)
                {
                    childContent.Children.Add(new TextBlock
                    {
                        Text = "Записей пока нет",
                        Foreground = (Brush)Application.Current.Resources["BrushText"]
                    });
                }
                else
                {
                    foreach (var enrollment in childEnrollments)
                    {
                        childContent.Children.Add(new TextBlock
                        {
                            Text = $"• {enrollment.Schedule.Club.Name} — {GetDayName(enrollment.Schedule.DayOfWeek)} {enrollment.Schedule.TimeStart:hh\\:mm}–{enrollment.Schedule.TimeEnd:hh\\:mm}",
                            TextWrapping = TextWrapping.Wrap,
                            Foreground = (Brush)Application.Current.Resources["BrushText"],
                            Margin = new Thickness(0, 2, 0, 2)
                        });
                    }
                }

                childBlock.Child = childContent;
                EnrollmentsPanel.Children.Add(childBlock);
            }
        }

        private void BtnAddChild_Click(object sender, RoutedEventArgs e)
        {
            // Проверка лимита 5 детей
            int count = App.Context.Child.Count(c => c.UserId == App.CurrentUser.Id);
            if (count >= 5)
            {
                MessageBox.Show("Достигнут лимит: максимум 5 детей на одного родителя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var addWindow = new AddChildWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadData(); // Обновить список
            }
        }

        private string GetDayName(int day)
        {
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            return (day >= 1 && day <= 7) ? days[day - 1] : "???";
        }
    }
}