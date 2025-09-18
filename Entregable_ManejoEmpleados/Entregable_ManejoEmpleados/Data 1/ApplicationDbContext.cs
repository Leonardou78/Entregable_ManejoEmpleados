using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entregable_ManejoEmpleados.Models;
using Microsoft.EntityFrameworkCore;

namespace Entregable_ManejoEmpleados.Data_1
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Empleado> empleados {  get; set; }
        public DbSet<Departamento> departamentos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EntregableEmpleados;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
