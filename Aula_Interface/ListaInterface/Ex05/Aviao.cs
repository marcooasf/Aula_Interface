namespace Aula_Interface.ListaInterface.Ex05;

public class Aviao : ITransporte
{
    public void IniciarViagem(string destino)
    {
        Console.WriteLine($"\nIniciando viagem de avião para {destino}...");
    }

    public void FinalizarViagem()
    {
        Console.WriteLine("Finalizando viagem de avião...");
    }
}