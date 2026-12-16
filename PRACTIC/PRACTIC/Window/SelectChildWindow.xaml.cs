using PRACTIC.Entities;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace PRACTIC.Windows
{
    public partial class SelectChildWindow : Window
    {
        private int _scheduleId;

        public SelectChildWindow(int scheduleId, List<Child> children)
        {
            InitializeComponent();
            _scheduleId = scheduleId;
            ListChildren.ItemsSource = children;
        }

        private void BtnEnroll_Click(object sender, RoutedEventArgs e)
        {
            if (ListChildren.SelectedItem is Child child)
            {
                using (var transaction = App.Context.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                var schedule = App.Context.Schedule.FirstOrDefault(s => s.Id == _scheduleId);
                if (schedule == null)
                {
                    MessageBox.Show("Расписание кружка не найдено.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверка, не записан ли уже на этот кружок
                bool alreadyEnrolled = App.Context.Enrollment.Any(en => en.ChildId == child.Id && en.Schedule.ClubId == schedule.ClubId);

                if (alreadyEnrolled)
                {
                    MessageBox.Show("Этот ребёнок уже записан на данный кружок.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Нельзя записать ребёнка на занятия, которые пересекаются по времени
                bool hasTimeConflict = App.Context.Enrollment.Any(en =>
                    en.ChildId == child.Id &&
                    en.Schedule.DayOfWeek == schedule.DayOfWeek &&
                    en.Schedule.TimeStart < schedule.TimeEnd &&
                    schedule.TimeStart < en.Schedule.TimeEnd);

                if (hasTimeConflict)
                {
                    MessageBox.Show(
                        "Ребёнок уже записан на другой кружок в этот день и это время.",
                        "Невозможно записать",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Проверка свободных мест
                var club = App.Context.Club.FirstOrDefault(c => c.Id == schedule.ClubId);
                if (club == null)
                {
                    MessageBox.Show("Кружок не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int taken = App.Context.Enrollment.Count(en => en.Schedule.ClubId == club.Id);

                if (taken >= club.MaxCapacity)
                {
                    MessageBox.Show("Свободных мест на этот кружок нет.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Запись
                App.Context.Enrollment.Add(new Enrollment
                {
                    ChildId = child.Id,
                    ScheduleId = _scheduleId,
                    EnrolledAt = System.DateTime.Now
                });
                try
                {
                    App.Context.SaveChanges();
                    transaction.Commit();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Не удалось записать ребёнка: {ex.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                MessageBox.Show("Ребёнок успешно записан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                }
            }
            else
            {
                MessageBox.Show("Выберите ребёнка из списка.");
            }
        }
    }
}