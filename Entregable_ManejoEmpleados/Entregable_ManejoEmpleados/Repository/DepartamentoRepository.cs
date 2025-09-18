using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entregable_ManejoEmpleados.Data_1;
using Entregable_ManejoEmpleados.Models;
using Microsoft.Identity.Client;

namespace Entregable_ManejoEmpleados.Repository
{
    public static class DepartamentoRepository
    {

        public static Departamento? BuscarDepartamento(string nombre)
        {
            using var context = new ApplicationDbContext();
            return context.departamentos.FirstOrDefault(d => d.Nombre == nombre);
        }
        public static void GuardarDepartamento(Departamento departamento)
        {
            using var context = new ApplicationDbContext();

            context.Add(departamento);
            context.SaveChanges();
        }
    }
}
