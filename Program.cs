using Lección_Pluas.Models;
using Lección_Pluas.Context;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.Extensions.Primitives;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

Menu();
static void Menu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Seleccione una opción:");
        Console.WriteLine("1. Agregar Perro");
        Console.WriteLine("2. Buscar Perro por el nombre:");
        Console.WriteLine("3. Listar Perros");
        Console.WriteLine("4. Actualizar datos de un Perro");
        Console.WriteLine("5. Eliminar Perro");
        Console.WriteLine("0. Salir");
        Console.WriteLine("Porfavor seleccione una opción: ");
        string opcion = Console.ReadLine();
        switch (opcion)
        {
            case "1":
                AgregarPerro();
                break;
            case "2":
                BuscarPerro();
                break;
            case "3":
                ListarPerros();
                break;
            case "4":
                ActualizarPerro();
                break;
            case "5":
                EliminarPerro();
                break;
            case "0":
                return;
                break;
            default:
                Console.WriteLine("Opción no válida, intente de nuevo.");
                break;
        }
    }



    static void EliminarPerro()
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("=        Eliminar un Perro       =");
        Console.WriteLine("==================================");
        string nombre = Console.ReadLine();
        var db = new ContexLeccion();
        var perro = db.perros.FirstOrDefault(p => p.nombre == nombre);
        if (perro != null)
        {
            db.perros.Remove(perro);
            db.SaveChanges();
            Console.WriteLine($"El perro con nombre {nombre} ha sido eliminado.");
        }
        else
        {
            Console.WriteLine($"No se encontró un perro con el nombre {nombre}.");
        }
        Console.ReadLine();
    }

    static void ActualizarPerro()
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("=  Actualizar datos de un Perro  =");
        Console.WriteLine("==================================");
        string nombre = Console.ReadLine();
        var db = new ContexLeccion();
        var perro = db.perros.FirstOrDefault(p => p.nombre == nombre);
        if (perro != null)
        {
            Console.WriteLine("Ingrese el nuevo nombre: ");
            perro.nombre = Console.ReadLine();
            Console.WriteLine("Ingrese la nueva raza: ");
            perro.raza = Console.ReadLine();
            Console.WriteLine("Ingrese el nuevo color: ");
            perro.color = Console.ReadLine();
            Console.WriteLine("Ingrese la nueva edad: ");
            perro.edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese la nueva fecha de nacimiento (yyyy-MM-dd): ");
            perro.fecha_nacimiento = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Ingrese el nuevo peso (kg): ");
            perro.peso = Convert.ToDecimal(Console.ReadLine());
            db.SaveChanges();
            Console.WriteLine($"Los datos del perro con nombre {perro.nombre} han sido actualizados.");
        }
        else
        {
            Console.WriteLine($"Los datos del perro con nombre  {perro.nombre}  han sido actualizados.");
        }
        Console.ReadLine();

    }

    static void ListarPerros()
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("=       Listado de Perros        =");
        Console.WriteLine("==================================");
        var db = new ContexLeccion();

        var perros = db.perros.ToList();
        foreach (var perro in perros)
        {
            perro.ImprimirInformacion();
            Console.WriteLine("-------------------------------");
        }
        Console.ReadLine();
    }
    static void BuscarPerro()
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("=       Buscar Perro por ID      =");
        Console.WriteLine("==================================");
        string nombre = Console.ReadLine();
        var db = new ContexLeccion();
        var perro = db.perros.FirstOrDefault(p => p.nombre == nombre);
        if (perro != null)
        {
            perro.ImprimirInformacion();
        }
        else
        {
            Console.WriteLine($"No se encontró un perro con el nombre {nombre}.");
        }
        Console.ReadLine();
    }
    static void AgregarPerro()
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("=       Gestión de Perros        =");
        Console.WriteLine("==================================");
        Console.Write("Ingrese el nombre que desee Asignar: ");
        string nombre = Console.ReadLine();
        Console.WriteLine();
        Console.Write("Ingrese la Raza del Perro: ");
        string raza = Console.ReadLine();
        Console.WriteLine();
        Console.Write("Ingrese el Color del Perro: ");
        string color = Console.ReadLine();
        Console.WriteLine();
        Console.Write("Ingrese la edad del Perro: ");
        int edad = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine();
        Console.Write("Ingrese la Fecha de Nacimiento (yyyy-MM-dd): ");
        string fecha_nacimiento = Console.ReadLine();
        Console.WriteLine();
        Console.Write("Ingrese el peso (kg) del Perro: ");
        decimal peso = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine();

        Perro objPerro = new Perro(nombre, raza, color, edad, Convert.ToDateTime(fecha_nacimiento), peso);
        var db = new ContexLeccion();
        db.perros.Add(objPerro);
        db.SaveChanges();
        Console.WriteLine($"El Perro {nombre} ha sido agregado con éxito.");
        Console.ReadLine();
    }
}