
using System.Data.Entity;
using КоршиковТПБАИ2401Лаба1.Model;

namespace КоршиковТПБАИ2401Лаба1;

public class CompanyEntities : DbContext
{
    static CompanyEntities()
    {
        Database.SetInitializer<CompanyEntities>(
            new CompanyInitializer());
    }

    public CompanyEntities()
        : base(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KorshikovLab3;Integrated Security=True;")
    {
    }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Person> Persons { get; set; }
}
