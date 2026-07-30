namespace Aula_Interface.ListaInterface.Ex07;

public class CarrinhoDeCompras
{
    public List<IFretavel> Itens  { get; set; } = new List<IFretavel>();

    public decimal CalcularFreteTotal(decimal distanciaKm)
    {
        decimal total = 0;

        foreach (IFretavel item in Itens)
        {
            total += item.CalcularFrete(distanciaKm);
        }
        
        return total;
    }
}