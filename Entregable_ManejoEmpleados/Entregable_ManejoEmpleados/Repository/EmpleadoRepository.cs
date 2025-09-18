using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entregable_ManejoEmpleados.Data_1;
using Entregable_ManejoEmpleados.Models;

namespace Entregable_ManejoEmpleados.Repository
{
    public static class EmpleadoRepository
    {
        public static void GuardarEmpleado(Empleado empleado)
        {
            using var context = new ApplicationDbContext();

            context.Add(empleado);
            context.SaveChanges();
        }
        public static Empleado? EmailRegistrado(string email)
        {
            using var context = new ApplicationDbContext();

            return context.empleados.FirstOrDefault(e => e.Email == email);
        }
        public static void ActualizarSalarioEmpleado(string email, double nuevoSalario)
        {
            using var context = new ApplicationDbContext();

            var Empleado = context.empleados.FirstOrDefault(e=>e.Email==email);
            if (Empleado != null) 
            {
                Empleado.Salario = nuevoSalario;
                context.SaveChanges();
                Console.WriteLine("Nuevo salario registrado.");
            }
        }
        public static void EliminarEmpleado(Empleado empleado)
        {
            using var context = new ApplicationDbContext();

            context.empleados.Remove(empleado);
            context.SaveChanges();
            Console.WriteLine("El empleado ha sido eliminado.");
        }

        public static void MostrarEstadistica()
        {
            using var context = new ApplicationDbContext();

            int totalEmpleados = context.empleados.Count();

            double promedioSalario = context.empleados.Average(e=>e.Salario);

            double salarioMaximo = context.empleados.Max(e=>e.Salario);
            double salarioMinimo = context.empleados.Min(e=>e.Salario);
            Console.WriteLine($"Total de empleados: {totalEmpleados}");
            Console.WriteLine($"Promedio de salarios: {promedioSalario}");
            Console.WriteLine($"Salario máximo: {salarioMaximo}");
            Console.WriteLine($"Salario mínimo: {salarioMinimo}");

            var empleadospordepartamento = context.empleados
                .GroupBy(e => e.IdDepartamento)
                .Select(g => new
                {
                    IdDepartamento = g.Key,
                    CantidadEmpleados = g.Count()
                }).ToList();
            Console.WriteLine("Cantidad de empleados por departamento:");
            foreach (var d in empleadospordepartamento)
            {
                Console.WriteLine($"Departamento {d.IdDepartamento}: {d.CantidadEmpleados} empleados");
            }
        }
    }
}
