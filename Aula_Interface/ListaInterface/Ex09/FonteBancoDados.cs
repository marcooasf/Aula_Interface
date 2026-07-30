namespace Aula_Interface.ListaInterface.Ex09;

public class FonteBancoDados : IFonteDados
{
    public List<string> BuscarVendas()
    {
        Console.WriteLine("\nBuscando vendas no banco de dados...");
        return new List<string>() {"Venda 1 - R$100",  "Venda 2 - R$350", "Venda 3 - R$650",   "Venda 4 - R$95"};
    }
}