namespace Aula_Interface.ListaInterface.Ex07;

public class ProdutoMovel : IFretavel
{
    public string Nome { get; set; }
    
    public decimal PrecoBase { get; set; }
    
    public decimal CalcularFrete(decimal distanciaKm)
    {
        return (distanciaKm*2.5m)+20;
    }
}