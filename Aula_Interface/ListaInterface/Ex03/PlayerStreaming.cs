namespace Aula_Interface.ListaInterface.Ex03;

public class PlayerStreaming : IReprodutorMultimidia
{
    public void Play()
    {
        Console.WriteLine("\nReproduzindo streaming...");
    }

    public void Pause()
    {
        Console.WriteLine("\nParando streaming...");
    }

    public void Stop()
    {
        Console.WriteLine("\nEncerrando o streaming...");
    }

    public void Avancar(int segundos)
    {
        Console.WriteLine($"\nAvançando {segundos} segundos no streaming...");
    }
}