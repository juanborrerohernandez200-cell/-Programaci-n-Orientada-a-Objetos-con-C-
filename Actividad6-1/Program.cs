var carrito = new Carrito();
carrito.Agregar("Cafe", 4500);
carrito.Agregar("Azucar", 2500);
Console.WriteLine($"{carrito.Items.Count} items, total {carrito.Total}");

record Item(string Nombre, decimal Precio);

class Carrito
{
    private readonly List<Item> items = [];

    public IReadOnlyList<Item> Items => items;
    public decimal Total => items.Sum(i => i.Precio);

    public void Agregar(string nombre, decimal precio) => items.Add(new Item(nombre, precio));
}
