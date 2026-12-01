Console.WriteLine(new Producto("Cafe", 45000));
class Producto(string nombre, decimal precio)
{
    public override string ToString() => $"Producto: {nombre}, Precio: {precio}";
}