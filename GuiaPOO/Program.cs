var gato = new Mascota("Misu", 3);
gato.Presentarse();
class Mascota (string nombre, int edad)
{
    public void Presentarse() =>
        Console.WriteLine($"Soy {nombre} y tengo {edad} años.");
}