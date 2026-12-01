List<Figura> figuras = [new Figura(), new Rectangulo(2, 3), new Triangulo(4, 5)];
foreach (var f in figuras)
{
    Console.WriteLine($"{f.Nombre()}; {f.Area()}");
}
class Figura
{
    public virtual string Nombre() => "Figura genérica";
    public virtual double Area() => 0;
}

class Rectangulo (double ancho, double alto) : Figura
{
    public override string Nombre() => "Rectángulo";
    public override double Area() => ancho * alto;
}

class Triangulo (double b, double h) : Figura
{
    public override string Nombre() => "Triángulo";
    public override double Area() => (b * h) / 2;
}