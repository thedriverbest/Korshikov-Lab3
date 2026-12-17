using System;
using System.Data.Entity;
using КоршиковТПБАИ2401Лаба1.Model;

namespace КоршиковТПБАИ2401Лаба1;

public class CompanyInitializer :
    CreateDatabaseIfNotExists<CompanyEntities>
{
    protected override void Seed(CompanyEntities context)
    {
        var director = new Role
        {
            NameRole = "Директор"
        };

        var accountant = new Role
        {
            NameRole = "Бухгалтер"
        };

        var manager = new Role
        {
            NameRole = "Менеджер"
        };

        context.Roles.Add(new Role
        {
            NameRole = "Не задано"
        });

        context.Roles.Add(director);
        context.Roles.Add(accountant);
        context.Roles.Add(manager);

        context.Persons.Add(new Person
        {
            FirstName = "Иван",
            LastName = "Иванов",
            Birthday = new DateTime(1980, 2, 28),
            Role = director
        });

        context.Persons.Add(new Person
        {
            FirstName = "Петр",
            LastName = "Петров",
            Birthday = new DateTime(1981, 3, 20),
            Role = accountant
        });

        context.Persons.Add(new Person
        {
            FirstName = "Виктор",
            LastName = "Викторов",
            Birthday = new DateTime(1982, 4, 16),
            Role = manager
        });

        context.Persons.Add(new Person
        {
            FirstName = "Сидор",
            LastName = "Сидоров",
            Birthday = new DateTime(1983, 5, 10),
            Role = manager
        });

        context.SaveChanges();

        base.Seed(context);
    }
}