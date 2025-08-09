using System;

public class Libro
{
    public string Nombre { get; set; }
    public string Autor { get; set; }

    private int _anioEdicion;
    public int AnioEdicion
    {
        get => _anioEdicion;
        set
        {
            if (value > 0 && value <= DateTime.Now.Year)
                _anioEdicion = value;
            else
                throw new ArgumentOutOfRangeException("El año de edición no puede ser mayor al actual o menor que 1.");
        }
    }

    public Libro(string nombre, string autor, int anioEdicion)
    {
        Nombre = nombre;
        Autor = autor;
        AnioEdicion = anioEdicion;
    }

    public bool EsNuevo()
    {
        int antiguedad = DateTime.Now.Year - AnioEdicion;
        return antiguedad < 1;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Libro: {Nombre}, Autor: {Autor}, Año de edición: {AnioEdicion}");
        Console.WriteLine(EsNuevo() 
            ? "📗 Este libro tiene menos de 1 año de antigüedad." 
            : "📕 Este libro tiene 1 año o más de antigüedad.");
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Crear libros
        var libro1 = new Libro("C# Avanzado", "Juan Pérez", DateTime.Now.Year);
        var libro2 = new Libro("Programación Orientada a Objetos", "María López", 2022);

        // Mostrar información de cada libro
        libro1.MostrarInformacion();
        libro2.MostrarInformacion();

        Console.WriteLine("Presiona una tecla para salir...");
        Console.ReadKey();
    }
}
