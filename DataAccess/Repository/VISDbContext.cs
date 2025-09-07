using DataAccess.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class VISDbContext : DbContext
    {
        public VISDbContext()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server= (localdb)\\MSSQLLocalDB;database=VISDB;Integrated security = true");
        }

        public DbSet<AdminUser > AdminUsers { get; set; }
        public DbSet<Voter> Voters { get; set; }
        public DbSet<City> Cities { get; set; }

    }
}
