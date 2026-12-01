new Servicio(new ConsoleLogger()).Ejecutar();

interface ILogger { void Log(string mensaje); }
class ConsoleLogger : ILogger
{
    public void Log(string mensaje) => Console.WriteLine("LOG: " + mensaje);
}

class Servicio(ILogger logger)
{
    public void Ejecutar() => logger.Log("Ejecutando");
}