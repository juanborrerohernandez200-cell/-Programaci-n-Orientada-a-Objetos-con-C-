Console.WriteLine(new Auto("ABC123", 4).Detalle());
Console.WriteLine(new Moto("XYZ987").Detalle());

class Vehiculo(string placa)
{
    protected string Placa { get; } = placa;
    public string Describir() => $"Vehículo {Placa}";
}

class Auto(string placa, int puertas) : Vehiculo(placa)
{
    public string Detalle() => $"{Describir()} con {puertas} puertas";
}

class Moto(string placa) : Vehiculo(placa)
{
    public string Detalle() => $"{Describir()} de dos ruedas";
}