using System;

class Program
{
    static void Main()
    {
        int width = 7;
        int height = 5;

        width += 3;
        height -= 2;

        int area = width * height;
        int perimetro = 2 * (width + height);

        Console.WriteLine("--- VALORES ACTUALIZADOS ---");
        Console.WriteLine($"Nueva Base: {width}");
        Console.WriteLine($"Nueva Altura: {height}");
        Console.WriteLine("----------------------------");
        Console.WriteLine($"Nuevo Perímetro: {perimetro}");
        Console.WriteLine($"Nueva Área: {area}");



    }
}