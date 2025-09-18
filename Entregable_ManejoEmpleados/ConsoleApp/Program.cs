



using Entregable_ManejoEmpleados.Data_1;
using Entregable_ManejoEmpleados.Models;
using Entregable_ManejoEmpleados.Repository;

bool salir = false;


while (salir == false)
{
    MostrarMenu();
    int opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.WriteLine("Ingrese el nombre: ");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el Email: ");
            string email = Console.ReadLine();
            var registrado = EmpleadoRepository.EmailRegistrado(email);

            if (registrado == null)
            {
                Console.WriteLine("Ingrese el Nombre del departamento: ");
                string nombredepartamento = Console.ReadLine();
                var departamento = DepartamentoRepository.BuscarDepartamento(nombredepartamento);
                if(departamento == null)
                {
                    Console.WriteLine("No existe ese departamento.");
                }
                else
                {
                    Console.WriteLine("Ingrese el salario: ");
                    double salario = double.Parse(Console.ReadLine());
                    Empleado nuevoEmpleado = new Empleado
                    {
                        Nombre = nombre,
                        Email = email,
                        IdDepartamento = departamento.ID,
                        Salario = salario
                    };
                    EmpleadoRepository.GuardarEmpleado(nuevoEmpleado);
                }
                

                
            }
            else
            {
                Console.WriteLine("El email ya se encuentra registrado.");
            }


            break;
        case 2:
            Console.WriteLine("Ingrese el email del empleado: ");
            email= Console.ReadLine();
            registrado = EmpleadoRepository.EmailRegistrado(email);
            if (registrado == null)
            {
                Console.WriteLine("El email no esta registrado.");
            }
            else
            {
                Console.WriteLine("Ingrese el nuevo salario: ");
                double nuevoSalario = double.Parse(Console.ReadLine());

                EmpleadoRepository.ActualizarSalarioEmpleado(email, nuevoSalario);
            }
            break;
        case 3:
            Console.WriteLine("Ingrese el email del empleado: ");
            email = Console.ReadLine();
            registrado = EmpleadoRepository.EmailRegistrado(email);
            if (registrado == null)
            {
                Console.WriteLine("El email no esta registrado.");
            }
            else
            {
                EmpleadoRepository.EliminarEmpleado(registrado);
            }
            break;
        case 4:
            Console.WriteLine("Ingrese el nombre del departamento: ");
            nombre = Console.ReadLine();
            var existeDepartamento = DepartamentoRepository.BuscarDepartamento(nombre);

            if (existeDepartamento != null)
            {
                Console.WriteLine("Ya existe un departamento con ese nombre.");
            }
            else
            {
                Console.WriteLine("Ingrese la descripcion: ");
                string descripcion = Console.ReadLine();
                Departamento nuevoDepartamento = new Departamento
                {
                    Nombre = nombre,
                    Descripcion = descripcion
                };
                DepartamentoRepository.GuardarDepartamento(nuevoDepartamento);
            }
            
            break;
        case 5:
            EmpleadoRepository.MostrarEstadistica();
            break;
        case 6:
            salir = true;
            break;

    }
}



void MostrarMenu()
{
    Console.WriteLine("**-Menu de Consola-**");
    Console.WriteLine("Seleccione Una Opción: ");
    Console.WriteLine("1 - Registrar nuevo empleado");
    Console.WriteLine("2 - Actualizar salario de empleado");
    Console.WriteLine("3 - Eliminar empleado");
    Console.WriteLine("4 - Registrar nuevo departamento");
    Console.WriteLine("5 - Estadísticas de empleados");
    Console.WriteLine("6 - Salir");
}