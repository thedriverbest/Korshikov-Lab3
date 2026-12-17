
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using КоршиковТПБАИ2401Лаба1.Helper;
using КоршиковТПБАИ2401Лаба1.Model;
using КоршиковТПБАИ2401Лаба1.View;

namespace КоршиковТПБАИ2401Лаба1.ViewModel;

public class RoleViewModel : Notify
{
    public ObservableCollection<Role> ListRole { get; } = new();

    Role selected;

    public Role SelectedRole
    {
        get => selected;
        set
        {
            Set(ref selected, value);
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand AddRole { get; }
    public RelayCommand EditRole { get; }
    public RelayCommand DeleteRole { get; }

    public RoleViewModel()
    {
        AddRole = new(() =>
        {
            var r = new Role();

            if (Edit(r, "Новая должность"))
            {
                Execute(() =>
                {
                    using var context = new CompanyEntities();

                    context.Roles.Add(r);
                    context.SaveChanges();

                    GetRoles();
                });
            }
        });

        EditRole = new(() =>
        {
            var r = SelectedRole.ShallowCopy();

            if (Edit(r, "Редактирование должности"))
            {
                Execute(() =>
                {
                    using var context = new CompanyEntities();

                    var role = context.Roles.Find(r.Id);

                    if (role != null)
                    {
                        role.NameRole = r.NameRole.Trim();
                        context.SaveChanges();
                    }

                    GetRoles();
                });
            }
        }, () => SelectedRole != null);

        DeleteRole = new(() =>
        {
            var id = SelectedRole.Id;

            Execute(() =>
            {
                using var context = new CompanyEntities();

                if (context.Persons.Any(p => p.RoleId == id))
                {
                    MessageBox.Show(
                        "Должность используется сотрудниками.");
                    return;
                }

                if (MessageBox.Show(
                    "Удалить должность?",
                    "Предупреждение",
                    MessageBoxButton.OKCancel)
                    == MessageBoxResult.OK)
                {
                    var role = context.Roles.Find(id);

                    if (role != null)
                    {
                        context.Roles.Remove(role);
                        context.SaveChanges();
                    }

                    GetRoles();
                }
            });
        }, () => SelectedRole != null);

        Execute(GetRoles);
    }

    private void GetRoles()
    {
        using var context = new CompanyEntities();

        var roles = context.Roles
            .OrderBy(r => r.NameRole)
            .ToList();

        SelectedRole = null;
        ListRole.Clear();

        foreach (var role in roles)
        {
            ListRole.Add(role);
        }
    }

    private bool Edit(Role r, string title)
    {
        return new WindowNewRole
        {
            DataContext = r,
            Title = title
        }.ShowDialog() == true;
    }

    private void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.GetBaseException().Message,
                "Ошибка работы с базой данных");
        }
    }
}
