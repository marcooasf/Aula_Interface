namespace Aula_Interface.ListaInterface.Ex09;

public class ExportadorCSV : IExportador
{
    public void Exportar(List<string> dados)
    {
        Console.WriteLine("\nExportando dados para CSV...");
        foreach (string linha in dados)
        {
            Console.WriteLine(linha.Replace(" - ", ";"));
        }
    }
}