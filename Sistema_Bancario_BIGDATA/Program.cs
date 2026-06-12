using BancoBigData.Models;

using var context = new BancoContext();

Console.WriteLine("Conexión exitosa a BANCO_BIGDATA");
if (Environment.UserInteractive)
{
    try
    {
        Console.ReadKey();
    }
    catch (InvalidOperationException)
    {
        // La entrada de consola ha sido redirigida o no está disponible
    }
}