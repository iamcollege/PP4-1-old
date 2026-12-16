using PRACTIC.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace PRACTIC.Windows
{
    public partial class EditClubWindow : Window
    {
        private Club _editingClub = null;

        public EditClubWindow()
        {
            InitializeComponent();
            FillDays();
        }

        public EditClubWindow(Club club)
        {
            InitializeComponent();
            FillDays();

            _editingClub = club;
            TxtTitle.Text = "Редактирование кружка";
            TBoxName.Text = club.Name;
            TBoxDescription.Text = club.Description;
            TBoxCapacity.Text = club.MaxCapacity.ToString();

            // Загружаем существующее расписание (если есть)
            var schedules = App.Context.Schedule.Where(s => s.ClubId == club.Id).ToList();
            if (schedules.Count > 0)
            {
                ComboDay1.SelectedValue = schedules[0].DayOfWeek;
                TBoxTimeStart1.Text = schedules[0].TimeStart.ToString(@"hh\:mm");
                TBoxTimeEnd1.Text = schedules[0].TimeEnd.ToString(@"hh\:mm");
            }
            if (schedules.Count > 1)
            {
                ComboDay2.SelectedValue = schedules[1].DayOfWeek;
                TBoxTimeStart2.Text = schedules[1].TimeStart.ToString(@"hh\:mm");
                TBoxTimeEnd2.Text = schedules[1].TimeEnd.ToString(@"hh\:mm");
            }
        }

        private void FillDays()
        {
            // Заполняем выпадающие списки днями недели
            var days = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int, string>(1, "Понедельник"),
                new KeyValuePair<int, string>(2, "Вторник"),
                new KeyValuePair<int, string>(3, "Среда"),
                new KeyValuePair<int, string>(4, "Четверг"),
                new KeyValuePair<int, string>(5, "Пятница"),
                new KeyValuePair<int, string>(6, "Суббота"),
                new KeyValuePair<int, string>(7, "Воскресенье")
            };

            ComboDay1.ItemsSource = days;
            ComboDay1.DisplayMemberPath = "Value";
            ComboDay1.SelectedValuePath = "Key";
            ComboDay1.SelectedIndex = 0;

            // Для второго дня делаем копию списка (чтобы выбор был независимым)
            ComboDay2.ItemsSource = days.ToList();
            ComboDay2.DisplayMemberPath = "Value";
            ComboDay2.SelectedValuePath = "Key";
            ComboDay2.SelectedIndex = 3; // По умолчанию Четверг
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var name = TBoxName.Text.Trim();
            var desc = TBoxDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(desc))
            {
                MessageBox.Show("Заполните название и описание."); return;
            }
            if (!int.TryParse(TBoxCapacity.Text, out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Введите корректное количество мест."); return;
            }

            // Парсим время
            if (!TimeSpan.TryParseExact(TBoxTimeStart1.Text, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan start1) ||
                !TimeSpan.TryParseExact(TBoxTimeEnd1.Text, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan end1) ||
                !TimeSpan.TryParseExact(TBoxTimeStart2.Text, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan start2) ||
                !TimeSpan.TryParseExact(TBoxTimeEnd2.Text, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan end2))
            {
                MessageBox.Show("Неверный формат времени. Используйте ЧЧ:ММ (например, 15:00)."); return;
            }

            if (ComboDay1.SelectedValue == null || ComboDay2.SelectedValue == null)
            {
                MessageBox.Show("Выберите дни недели."); return;
            }

            if (start1 >= end1 || start2 >= end2)
            {
                MessageBox.Show("Время окончания должно быть позже времени начала."); return;
            }

            int day1 = (int)ComboDay1.SelectedValue;
            int day2 = (int)ComboDay2.SelectedValue;

            if (day1 == day2)
            {
                MessageBox.Show("Выберите два разных дня недели."); return;
            }

            if (_editingClub == null)
            {
                // СОЗДАНИЕ НОВОГО КРУЖКА
                var newClub = new Club { Name = name, Description = desc, MaxCapacity = capacity };
                App.Context.Club.Add(newClub);
                try
                {
                    App.Context.SaveChanges(); // Сохраняем, чтобы получить ID кружка
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось сохранить кружок: {ex.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Создаем расписание
                App.Context.Schedule.Add(new Schedule { ClubId = newClub.Id, DayOfWeek = day1, TimeStart = start1, TimeEnd = end1 });
                App.Context.Schedule.Add(new Schedule { ClubId = newClub.Id, DayOfWeek = day2, TimeStart = start2, TimeEnd = end2 });
            }
            else
            {
                // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕГО
                _editingClub.Name = name;
                _editingClub.Description = desc;
                _editingClub.MaxCapacity = capacity;

                // Удаляем старое расписание
                var oldSchedules = App.Context.Schedule.Where(s => s.ClubId == _editingClub.Id).ToList();
                if (oldSchedules.Count > 0)
                {
                    var oldScheduleIds = oldSchedules.Select(s => s.Id).ToList();
                    var oldEnrollments = App.Context.Enrollment
                        .Where(enrollment => oldScheduleIds.Contains(enrollment.ScheduleId))
                        .ToList();

                    App.Context.Enrollment.RemoveRange(oldEnrollments);
                    App.Context.Schedule.RemoveRange(oldSchedules);
                }

                // Добавляем новое
                App.Context.Schedule.Add(new Schedule { ClubId = _editingClub.Id, DayOfWeek = day1, TimeStart = start1, TimeEnd = end1 });
                App.Context.Schedule.Add(new Schedule { ClubId = _editingClub.Id, DayOfWeek = day2, TimeStart = start2, TimeEnd = end2 });
            }

            try
            {
                App.Context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить расписание: {ex.Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}