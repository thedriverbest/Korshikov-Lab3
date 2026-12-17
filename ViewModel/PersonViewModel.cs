
using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using КоршиковТПБАИ2401Лаба1.Helper;
using КоршиковТПБАИ2401Лаба1.Model;
using КоршиковТПБАИ2401Лаба1.View;

namespace КоршиковТПБАИ2401Лаба1.ViewModel;

public class PersonViewModel : Notify
{
    public ObservableCollection<Person> ListPerson { get; } = new();

    Person selected;

    public Person SelectedPerson
    {
        get => selected;
        set
        {
            Set(ref selected, value);
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand AddPerson { get; }
    public RelayCommand EditPerson { get; }
    public RelayCommand DeletePerson { get; }

    public PersonViewModel()
    {
        AddPerson = new(() =>
        {
            var p = new Person();

            Execute(() =>
            {
                if (Edit(p, "Новый сотрудник"))
                {
                    using var context = new CompanyEntities();

                    p.Role = null;

                    context.Persons.Add(p);
                    context.SaveChanges();

                    GetPersons();
                }
            });
        });

        EditPerson = new(() =>
        {
            var p = SelectedPerson.ShallowCopy();

            Execute(() =>
            {
                if (Edit(p, "Редактирование сотрудника"))
                {
                    using var context = new CompanyEntities();

                    var person = context.Persons.Find(p.Id);

                    if (person != null)
                    {
                        person.FirstName = p.FirstName;
                        person.LastName = p.LastName;
                        person.Birthday = p.Birthday;
                        person.RoleId = p.RoleId;

                        context.SaveChanges();
                    }

                    GetPersons();
                }
            });
        }, () => SelectedPerson != null);

        DeletePerson = new(() =>
        {
            var id = SelectedPerson.Id;

            if (MessageBox.Show(
                "Удалить сотрудника?",
                "Предупреждение",
                MessageBoxButton.OKCancel)
                == MessageBoxResult.OK)
            {
                Execute(() =>
                {
                    using var context = new CompanyEntities();

                    var person = context.Persons.Find(id);

                    if (person != null)
                    {
                        context.Persons.Remove(person);
                        context.SaveChanges();
                    }

                    GetPersons();
                });
            }
        }, () => SelectedPerson != null);

        Execute(GetPersons);
    }

    private void GetPersons()
    {
        using var context = new CompanyEntities();

        var persons = context.Persons
            .Include(p => p.Role)
            .OrderBy(p => p.LastName)
            .ToList();

        SelectedPerson = null;
        ListPerson.Clear();

        foreach (var person in persons)
        {
            ListPerson.Add(person);
        }
    }

    private bool Edit(Person p, string title)
    {
        using var context = new CompanyEntities();

        var roles = context.Roles
            .OrderBy(r => r.NameRole)
            .ToList();

        return new WindowNewEmployee(roles)
        {
            DataContext = p,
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
