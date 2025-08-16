using System;

class Program
{
    static void Main(string[] args)
    {
        // Crear objetos con datos pre-cargados
        Telefono telefono = new Telefono("Samsung", "Galaxy S23");
        Laptop laptop = new Laptop("Dell", "XPS 15", 85);

        // Mostrar estado inicial
        Console.WriteLine("Estado inicial de los dispositivos:");
        telefono.MostrarEstado();
        laptop.MostrarEstado();

        Console.WriteLine("\nEncendiendo dispositivos...");
        telefono.Encender();
        telefono.MostrarEstado();

        laptop.Encender();
        laptop.MostrarEstado();

        Console.WriteLine("\nApagando dispositivos...");
        telefono.Apagar();
        telefono.MostrarEstado();

        laptop.Apagar();
        laptop.MostrarEstado();
    }
}
