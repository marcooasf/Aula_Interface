namespace Aula_Interface.ListaInterface.Ex09;

public class ExportadorPDF : IExportador
{
    public void Exportar(List<string> dados)
    {
        Console.WriteLine("\nExportando dados para PDF...");
        foreach (string linha in dados)
        {
            Console.WriteLine(linha);
        }
    }
}