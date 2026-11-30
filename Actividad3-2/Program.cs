var g = new Gerente("Ana", 5_000_000m, 800_000m);
Console.WriteLine($"{g.Nombre}: {g.Total()}");

class Empleado(string nombre, decimal salario)
{
    public string Nombre { get; } = nombre;
    public decimal Salario { get; } = salario;
}

sealed class Gerente(string nombre, decimal salario, decimal bono)
    : Empleado(nombre, salario)
{
    public decimal Total() => Salario + bono;
}