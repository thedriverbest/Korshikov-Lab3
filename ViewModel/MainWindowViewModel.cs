
using System.Windows;
using КоршиковТПБАИ2401Лаба1.Helper;
using КоршиковТПБАИ2401Лаба1.View;

namespace КоршиковТПБАИ2401Лаба1.ViewModel;

public class MainWindowViewModel
{
    public RelayCommand OpenEmployee { get; }
    public RelayCommand OpenRole { get; }
    public RelayCommand ExitApp { get; }

    public MainWindowViewModel()
    {
        OpenEmployee = new(() =>
            new WindowEmployee(
                new PersonViewModel()).ShowDialog());

        OpenRole = new(() =>
            new WindowRole(
                new RoleViewModel()).ShowDialog());

        ExitApp = new(() =>
            Application.Current.Shutdown());
    }
}
