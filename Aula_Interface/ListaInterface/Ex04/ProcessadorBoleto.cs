namespace Aula_Interface.ListaInterface.Ex04;

public class ProcessadorBoleto : IProcessadorPagamento
{
    public void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine($"\nProcessando pagamento de {valor} via Boleto...");
        Console.WriteLine("█ ║▌║█║▌║ ║▌█║▌║█║ ▌║█║▌ ║█▌║║█ ▌║█║▌║█║ ║▌");
        Console.WriteLine("█ ║▌║█║▌║ ║▌█║▌║█║ ▌║█║▌ ║█▌║║█ ▌║█║▌║█║ ║▌");
        Console.WriteLine("█ ║▌║█║▌║ ║▌█║▌║█║ ▌║█║▌ ║█▌║║█ ▌║█║▌║█║ ║▌");
        Console.WriteLine("█ ║▌║█║▌║ ║▌█║▌║█║ ▌║█║▌ ║█▌║║█ ▌║█║▌║█║ ║▌");
        Console.WriteLine("█ ║▌║█║▌║ ║▌█║▌║█║ ▌║█║▌ ║█▌║║█ ▌║█║▌║█║ ║▌");
        Console.WriteLine("█ ║▌║█║▌║ ║▌█║▌║█║ ▌║█║▌ ║█▌║║█ ▌║█║▌║█║ ║▌");
        Console.WriteLine($"     7  8 9 1 2  3 4  5 6  7 8 9 0 {valor}");
        Console.WriteLine("\nPagamento via Boleto aprovado!");
    }

    public void CancelarPagamento()
    {
        Console.WriteLine("\nCancelando pagamento via Boleto...");
        Console.WriteLine("Pagamento via boleto cancelado!");
    }
}