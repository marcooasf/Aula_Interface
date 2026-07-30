namespace Aula_Interface.ListaInterface.Ex05;

public class Carro : ITransporte
{
    public void IniciarViagem(string destino)
    {
        Console.WriteLine($"\nIniciando viagem de carro para {destino}...");
    }

    public void FinalizarViagem()
    {
        Console.WriteLine("Finalizando viagem de carro...");
    }
}