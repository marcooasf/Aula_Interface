namespace Aula_Interface.ListaInterface.Ex07;

public class ProdutoLivro : IFretavel
{
    public string Titulo { get; set; }
    
    public decimal PrecoBase { get; set; }

    public decimal CalcularFrete(decimal distanciaKm)
    {
        return 5;
    }
}