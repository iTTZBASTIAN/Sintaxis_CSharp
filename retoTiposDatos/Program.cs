using System;

class Program
{
    static void Main()
    {
        int age = 25;
        double height = 1.75;
        bool is_student = true;
        string name = "Ana";
        char grade = 'A';

        Console.WriteLine("INFORMACION DE USUARIO");
        Console.WriteLine($"Estudiante: {is_student}");
        Console.WriteLine($"Nombre del usario: {name}");
        Console.WriteLine($"Edad del usuario: {age}");
        Console.WriteLine($"Altura del usuario; {height}");
        Console.WriteLine($"Grado del usuario: {grade}");

    }
}