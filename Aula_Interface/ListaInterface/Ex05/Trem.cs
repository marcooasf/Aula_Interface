namespace Aula_Interface.ListaInterface.Ex05;

public class Trem : ITransporte
{
    public void IniciarViagem(string destino)
    {
        Console.WriteLine($"\nIniciando viagem de trem para {destino}...");
    }

    public void FinalizarViagem()
    {
        Console.WriteLine("Finalizando viagem de trem...");
    }
}