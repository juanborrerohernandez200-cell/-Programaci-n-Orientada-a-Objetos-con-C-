IDescontable item = new Camiseta(50_000m);
Console.WriteLine(item.PrecioConDescuento(20));

interface IDescontable
{
    decimal Precio { get; }
    decimal PrecioConDescuento(decimal pct) => Precio - Precio * pct / 100;
}

class Camiseta(decimal precio) : IDescontable
{
    public decimal Precio { get; } = precio;
}