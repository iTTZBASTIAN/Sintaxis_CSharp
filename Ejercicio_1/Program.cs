//Ejercicio 1: Declaración e impresión de variables con distintos tipos de datos
using System;

// Clase principal
class Program
{
    static void Main()
    {
        // 1. String
        string nombreJugador = "Aragorn";

        // 2. NÚMEROS ENTEROS
        int nivel = 42;

        // 3. DECIMALES DE PRECISIÓN
        double salud = 95.5;

        // DECIMAL - m AÑADIDO
        decimal oro = 1500.75m;

        // 5. BOOLEANO
        bool tienePocion = true;

        // 6. UN SOLO CARÁCTER
        char rango = 'S';

        // 7. IMPRESION EN CONSOLA

        Console.WriteLine("--- ESTADO DEL JUGADOR ---");
        Console.WriteLine("Nombre: " + nombreJugador);
        Console.WriteLine("Rango: " + rango);
        Console.WriteLine("Nivel actual: " + nivel);
        Console.WriteLine("Puntos de vida: " + salud + "%");
        Console.WriteLine("Monedas de oro: $" + oro);
        Console.WriteLine("¿Tiene ítems de curación?: " + tienePocion);
        Console.WriteLine("--------------------------");
    }
}