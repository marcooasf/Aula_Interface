namespace Aula_Interface.ListaInterface;

public class Gato : IAnimal
{
    public void Falar()
    {
        Console.WriteLine($"O gato fez miau.");
    }

    public void Mover(int metros)
    {
        Console.WriteLine($"O gato se moveu {metros} metros.");
    }
}