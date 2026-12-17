
using System.Collections.Generic;

namespace КоршиковТПБАИ2401Лаба1.Model;

public class Role
{
    public int Id { get; set; }

    public string NameRole { get; set; } = "";

    public virtual ICollection<Person> Persons { get; set; }

    public Role()
    {
        Persons = new HashSet<Person>();
    }

    public Role ShallowCopy()
    {
        return new Role
        {
            Id = Id,
            NameRole = NameRole
        };
    }
}
