namespace Aula_Interface.ListaInterface.Ex03;

public class PlayerMP3 : IReprodutorMultimidia
{
    public void Play()
    {
        Console.WriteLine("\nReproduzindo música...");
    }

    public void Pause()
    {
        Console.WriteLine("\nParando música...");
    }

    public void Stop()
    {
        Console.WriteLine("\nEncerrando a música...");
    }

    public void Avancar(int segundos)
    {
        Console.WriteLine($"\nAvançando {segundos} segundos na música...");
    }
}
    