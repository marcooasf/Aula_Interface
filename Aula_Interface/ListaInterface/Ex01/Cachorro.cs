namespace Aula_Interface.ListaInterface;

public class Cachorro : IAnimal
{
    public void Falar()
    {
        Console.WriteLine($"O cachorro fez au au.");
    }

    public void Mover(int metros)
    {
        Console.WriteLine($"O cachorro se moveu {metros} metros.");
    }
}