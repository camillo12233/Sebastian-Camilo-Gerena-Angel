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
