namespace Aula_Interface.ListaInterface.Ex07;

public class ProdutoEletronico : IFretavel
{
    public string Nome { get; set; }
    
    public decimal PrecoBase { get; set; }
    
    public decimal CalcularFrete(decimal distanciaKm)
    {
        return distanciaKm;
    }
}