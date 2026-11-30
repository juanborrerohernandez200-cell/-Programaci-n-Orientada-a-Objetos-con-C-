var r = new Rectangulo(3, 4);
Console.WriteLine(r.Area());
Console.WriteLine(r.Perimetro());

class Rectangulo(double ancho, double alto)
    {
        public double Area() => ancho * alto;
        public double Perimetro() => 2 * (ancho + alto);
    }