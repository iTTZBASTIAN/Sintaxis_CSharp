//ejercicio 2: Uso de operadores aritméticos y de asignación para resolver cálculos básicos.
using System;

class Program
{
    static void Main()
    {
        // 1. Variables iniciales
        double precioOriginal = 150.0;
        double porcentajeDescuento = 15.0;
        int cantidadProductos = 3;

        // Subtotal
        double subtotal = precioOriginal * cantidadProductos;

        // Calculo de descuento
        double montoDescuento = subtotal * (porcentajeDescuento / 100);

        // Precio final
        double precioFinal = subtotal - montoDescuento;

        // impuesto extra de $5.00 agregado al total
        precioFinal += 5.0; 

        int unidadesSobrantes = cantidadProductos % 2; 

        double PromedioCostoPorProducto = precioFinal / cantidadProductos;

        // --- RESULTADOS ---
        Console.WriteLine("--- TICKET DE VENTA ---");
        Console.WriteLine("Subtotal: $" + subtotal);
        Console.WriteLine("Descuento (" + porcentajeDescuento + "%): -$" + montoDescuento);
        Console.WriteLine("Impuesto de manejo: +$5.00");
        Console.WriteLine("TOTAL A PAGAR: $" + precioFinal);
        Console.WriteLine("promedio de costo por producto: $" + PromedioCostoPorProducto);
        Console.WriteLine("-----------------------");
        Console.WriteLine("¿Productos pares? (0 es sí): " + unidadesSobrantes);
    }
}