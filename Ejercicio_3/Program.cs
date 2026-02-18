using System;

class Program
{
    static void Main()
    {
        string producto = "Laptop Gamer";
        int cantidad = 2;
        double precioTotal = 2400.50;
        double promedio = precioTotal / cantidad;

        // --- CON INTERPOLACIÓN DE STRINGS ---
        
        // 1. Ejemplo básico ($ antes de las comillas y {variables})
        Console.WriteLine($"Has comprado {cantidad} unidades de: {producto}.");

        // 2. Ejemplo con operaciones dentro de las llaves
        Console.WriteLine($"El total de su factura es: ${precioTotal}");

        // 3. Ejemplo avanzado: Formato de moneda o decimales
        // El ":F2" después de la variable indica que queremos solo 2 decimales (Fixed-point)
        Console.WriteLine($"El costo promedio por cada {producto} es de: ${promedio:F2}");

        // 4. Combinando todo en un gran mensaje
        string resumen = $"RESUMEN: Cliente compró {cantidad}x {producto} por un total de ${precioTotal}.";
        Console.WriteLine(resumen);
    }
}