namespace Aula_Interface.ListaInterface.Ex08;

public class Mago : IAtacar, ICurar
{
    public void Atacar()
    {
        Console.WriteLine("\nO mago lança um relâmpago!");
    }

    public void Curar()
    {
        Console.WriteLine("\nO mago lança uma magia de cura!");
    }
}