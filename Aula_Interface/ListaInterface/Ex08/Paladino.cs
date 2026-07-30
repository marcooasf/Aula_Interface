namespace Aula_Interface.ListaInterface.Ex08;

public class Paladino : IAtacar, IVoar, ICurar
{
    public void Atacar()
    {
        Console.WriteLine("\nO paladino ataca com sua espada sagrada!");
    }

    public void Voar()
    {
        Console.WriteLine("\nO paladino voa com sua montaria alada!");
    }

    public void Curar()
    {
        Console.WriteLine("\nO paladino lança uma magia de cura!");
    }
}