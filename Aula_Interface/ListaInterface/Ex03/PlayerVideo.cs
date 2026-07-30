namespace Aula_Interface.ListaInterface.Ex03;

public class PlayerVideo : IReprodutorMultimidia
{
    public void Play()
    {
        Console.WriteLine("\nReproduzindo vídeo...");
    }

    public void Pause()
    {
        Console.WriteLine("\nParando vídeo...");
    }

    public void Stop()
    {
        Console.WriteLine("\nEncerrando o vídeo...");
    }

    public void Avancar(int segundos)
    {
        Console.WriteLine($"\nAvançando {segundos} segundos no vídeo...");
    }
}