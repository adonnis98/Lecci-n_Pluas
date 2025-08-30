using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lección_Pluas.Context
{
    public class ContexLeccion : DbContext
    {
        public DbSet<Models.Perro> perros => Set<Models.Perro>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=PC6_LAB1\\SQLEXPRESS;Database=PERROS;Trusted_Connection=True;TrustServerCertificate=True;");
        }

    }
}
