namespace Aula_Interface.ListaInterface.Ex08;

public class Dragao : IAtacar, IVoar
{
    public void Atacar()
    {
        Console.WriteLine("\nO dragão ataca com uma bola de fogo!");
    }

    public void Voar()
    {
        Console.WriteLine("\nO dragão voa pelos céus batendo suas asas!");
    }
}