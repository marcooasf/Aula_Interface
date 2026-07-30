namespace Aula_Interface.ListaInterface.Ex04;

public class ProcessadorPayPal : IProcessadorPagamento
{
    public void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine($"\nProcessando pagamento de {valor} via PayPal...");
        Console.WriteLine("Aguardando conexão...");
        Console.WriteLine("Pagamento via PayPal aprovado!");
    }

    public void CancelarPagamento()
    {
        Console.WriteLine("\nCancelando pagamento via PayPal...");
        Console.WriteLine("Pagamento via PayPal cancelado!");
    }
}