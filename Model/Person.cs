
using System;

namespace КоршиковТПБАИ2401Лаба1.Model;

public class Person
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public DateTime Birthday { get; set; } = DateTime.Today;

    public virtual Role Role { get; set; }

    public Person ShallowCopy()
    {
        return new Person
        {
            Id = Id,
            RoleId = RoleId,
            FirstName = FirstName,
            LastName = LastName,
            Birthday = Birthday,
            Role = Role
        };
    }
}
