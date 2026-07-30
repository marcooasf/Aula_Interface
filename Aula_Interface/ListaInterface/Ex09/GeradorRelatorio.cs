namespace Aula_Interface.ListaInterface.Ex09;

public class GeradorRelatorio
{
    private IFonteDados FonteDados;
    private IExportador Exportador;

    public GeradorRelatorio(IFonteDados fonteDados, IExportador exportador)
    {
        this.FonteDados = fonteDados;
        this.Exportador = exportador;
    }

    public void Gerar()
    {
        List<string> dados = FonteDados.BuscarVendas();
        Exportador.Exportar(dados);
    }
}