var a = new Punto(1, 2);
var b = a;
var c = a.Clonar();
a.X = 99;
Console.WriteLine($"{b.X} {c.X}");

class Punto(int x, int y)
{
    public int X = x;
    public int Y = y;
    public Punto Clonar() => new Punto(X, Y);
}