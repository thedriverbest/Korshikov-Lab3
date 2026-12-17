
using System;
using System.Collections.Generic;
using System.Windows;
using КоршиковТПБАИ2401Лаба1.Model;

namespace КоршиковТПБАИ2401Лаба1.View;

public partial class WindowNewEmployee : Window
{
    public WindowNewEmployee(IEnumerable<Role> roles)
    {
        InitializeComponent();

        CbRole.ItemsSource = roles;
    }

    private void Save(object sender, RoutedEventArgs e)
    {
        if (DataContext is not Person person)
            return;

        if (string.IsNullOrWhiteSpace(person.FirstName) ||
            string.IsNullOrWhiteSpace(person.LastName) ||
            CbRole.SelectedItem is not Role ||
            !DpBirthday.SelectedDate.HasValue)
        {
            MessageBox.Show("Заполните все поля");
            return;
        }

        if (DpBirthday.SelectedDate.Value > DateTime.Today)
        {
            MessageBox.Show("Некорректная дата рождения");
            return;
        }

        person.FirstName = person.FirstName.Trim();
        person.LastName = person.LastName.Trim();
        person.RoleId = ((Role)CbRole.SelectedItem).Id;
        person.Birthday = DpBirthday.SelectedDate.Value;

        DialogResult = true;
    }
}
