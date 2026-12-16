using PRACTIC.Windows;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PRACTIC.Pages
{
    public partial class ClubsPage : Page
    {
        public ClubsPage()
        {
            InitializeComponent();
            LoadClubs();
        }

        private void LoadClubs()
        {
            ClubsPanel.Children.Clear();
            var clubs = App.Context.Club.ToList();

            foreach (var club in clubs)
            {
                var schedules = App.Context.Schedule.Where(s => s.ClubId == club.Id).ToList();

                Border card = new Border
                {
                    Background = (Brush)Application.Current.Resources["BrushSurface"],
                    BorderBrush = (Brush)Application.Current.Resources["BrushSecondary"],
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(15),
                    Margin = new Thickness(0, 0, 0, 15)
                };

                StackPanel stack = new StackPanel();
                stack.Children.Add(new TextBlock { Text = club.Name, FontSize = 18, FontWeight = FontWeights.Bold, Foreground = (Brush)Application.Current.Resources["BrushAccent"], Margin = new Thickness(0, 0, 0, 5) });
                stack.Children.Add(new TextBlock { Text = club.Description, FontSize = 14, Foreground = (Brush)Application.Current.Resources["BrushText"], TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) });

                var taken = App.Context.Enrollment.Count(e => e.Schedule.ClubId == club.Id);
                stack.Children.Add(new TextBlock { Text = $"Свободно: {club.MaxCapacity - taken} из {club.MaxCapacity}", FontSize = 12, Foreground = Brushes.Gray, Margin = new Thickness(0, 0, 0, 10) });

                if (schedules.Count == 0)
                {
                    stack.Children.Add(new TextBlock
                    {
                        Text = "Расписание пока не добавлено. Запись недоступна.",
                        FontSize = 13,
                        Foreground = Brushes.Gray,
                        TextWrapping = TextWrapping.Wrap
                    });
                    card.Child = stack;
                    ClubsPanel.Children.Add(card);
                    continue;
                }

                WrapPanel daysPanel = new WrapPanel();
                stack.Children.Add(new TextBlock
                {
                    Text = "Выберите время для записи:",
                    FontSize = 13,
                    Foreground = (Brush)Application.Current.Resources["BrushText"],
                    Margin = new Thickness(0, 0, 0, 8)
                });

                foreach (var sch in schedules)
                {
                    Button btn = new Button
                    {
                        Content = $"Записать: {GetDayName(sch.DayOfWeek)} {sch.TimeStart:hh\\:mm}",
                        Style = (Style)Application.Current.Resources["RedButton"],
                        Margin = new Thickness(0, 0, 10, 10),
                        Tag = sch.Id
                    };
                    btn.Click += BtnEnroll_Click;
                    daysPanel.Children.Add(btn);
                }
                stack.Children.Add(daysPanel);
                card.Child = stack;
                ClubsPanel.Children.Add(card);
            }
        }

        private void BtnEnroll_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Для записи в кружок необходимо войти или зарегистрироваться.", "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int scheduleId = (int)((Button)sender).Tag;
            var children = App.Context.Child.Where(c => c.UserId == App.CurrentUser.Id).ToList();

            if (children.Count == 0)
            {
                MessageBox.Show("У вас нет добавленных детей. Добавьте ребёнка в личном кабинете.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new ProfilePage());
                return;
            }

            var selectWindow = new SelectChildWindow(scheduleId, children);
            if (selectWindow.ShowDialog() == true)
            {
                LoadClubs(); // Обновить счетчик мест
            }
        }

        private string GetDayName(int day)
        {
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            return (day >= 1 && day <= 7) ? days[day - 1] : "???";
        }
    }
}