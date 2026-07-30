namespace Aula_Interface.ListaInterface;

public class Passaro : IAnimal
{
    public void Falar()
    {
        Console.WriteLine($"O passáro fez pru pru.");
    }

    public void Mover(int metros)
    {
        Console.WriteLine($"O passáro se moveu {metros} metros.");
    }
}