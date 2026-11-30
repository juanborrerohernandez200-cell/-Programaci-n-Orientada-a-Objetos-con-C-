var cuenta = new CuentaBancaria { Titular = "  Laura Gómez  " };
cuenta.Depositar(500_000m);
bool ok = cuenta.Retirar(700_000m);
Console.WriteLine($"{cuenta.Titular}|{cuenta.Saldo}|{ok}");
cuenta.Retirar(200_000m);
Console.WriteLine(cuenta.Saldo);

class CuentaBancaria
{
    public string Titular
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    public decimal Saldo { get; private set; }

    public void Depositar(decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser positivo");
        Saldo += monto;
    }

    public bool Retirar(decimal monto)
    {
        if (monto <= 0 || monto > Saldo) return false;
        Saldo -= monto;
        return true;
    }
}