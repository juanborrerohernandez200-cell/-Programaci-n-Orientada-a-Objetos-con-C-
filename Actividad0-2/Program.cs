// See https://aka.ms/new-console-template for more information
Console.WriteLine(new saludo().Decir("Ana"));

class Saludo
{
    public string Decir(string nombre) => $"Hola, {nombre}";
}
