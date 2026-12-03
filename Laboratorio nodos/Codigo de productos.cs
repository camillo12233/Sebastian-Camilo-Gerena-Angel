using System;
class Program
{
    static void Main()
    {
        NodoProducto p1 = new NodoProducto(101, "Teclado", 45000m, 5);
        NodoProducto p2 = new NodoProducto(102, "Mouse", 25000m, 10);
        NodoProducto p3 = new NodoProducto(103, "Monitor", 550000m, 3);
        NodoProducto p4 = new NodoProducto(104, "Diadema", 80000m, 7);      
        NodoProducto p5 = new NodoProducto(105, "Cable HDMI", 18000m, 12);  
        p1.Siguiente = p2;
        p2.Siguiente = p3;
        p3.Siguiente = p4;
        p4.Siguiente = p5;

        NodoProducto cabeza = p1;

        Console.WriteLine("=== INVENTARIO ANTES DE AGREGAR EL SEXTO PRODUCTO ===");
        MostrarInventario(cabeza);

        Console.WriteLine();
        Console.WriteLine(">>> Toma aquí la CAPTURA 1 (ANTES).");
        Console.WriteLine(">>> Presiona una tecla para agregar el sexto producto...");
        Console.ReadKey(true);
        Console.WriteLine();

        NodoProducto p6 = new NodoProducto(106, "Webcam", 120000m, 4);
        p5.Siguiente = p6;

        Console.WriteLine("=== INVENTARIO DESPUÉS DE AGREGAR EL SEXTO PRODUCTO ===");
        MostrarInventario(cabeza);

        Console.WriteLine();
        Console.WriteLine(">>> Toma aquí la CAPTURA 2 (DESPUÉS).");
        Console.WriteLine(">>> Presiona una tecla para salir...");
        Console.ReadKey(true);
    }

   
    static void MostrarInventario(NodoProducto cabeza)
    {
        NodoProducto? actual = cabeza;   
        decimal valorTotal = 0m;
        NodoProducto? masCaro = null;

        while (actual != null)
        {
            Console.WriteLine($"Código: {actual.Codigo} | Nombre: {actual.Nombre} | Precio: {actual.Precio:N0} COP | Cantidad: {actual.Cantidad}");

            valorTotal += actual.Precio * actual.Cantidad;

            if (masCaro == null || actual.Precio > masCaro.Precio)
            {
                masCaro = actual;
            }

            actual = actual.Siguiente;   
        }

        Console.WriteLine($"Valor total del inventario: {valorTotal:N0} COP");

        if (masCaro != null)
        {
            Console.WriteLine($"Producto más caro: {masCaro.Nombre} ({masCaro.Precio:N0} COP)");
        }
    }
}


public class NodoProducto
{
    public int Codigo;
    public string Nombre;
    public decimal Precio;
    public int Cantidad;
    public NodoProducto? Siguiente;   

    public NodoProducto(int codigo, string nombre, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Cantidad = cantidad;
        Siguiente = null;             
    }
}


