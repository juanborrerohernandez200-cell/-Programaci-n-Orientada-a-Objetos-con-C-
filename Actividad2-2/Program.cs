// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var t = new Temperatura { Celsius = 100 };
Console.WriteLine(t.Fahrenheit);

class Temperatura
{
    public double Celsius
    {
        get;
        set
        {
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value));
            field = value;
        }
    }

    public double Fahrenheit => Celsius * 9 / 5 + 32;
}