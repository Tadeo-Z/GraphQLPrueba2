using GraphQLPrueba2.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLPrueba2.Data
{
    public class EntityDatabaseContext : DbContext
    {
        public EntityDatabaseContext(DbContextOptions<EntityDatabaseContext> options) : base(options)
        {
        }

        public DbSet<Employee> EmployeeEntity { get; set; }
        public DbSet<Review> ReviewEntity { get; set; }
    }
}
