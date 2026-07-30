namespace Aula_Interface.ListaInterface.Ex04;

public class ProcessadorCartaoCredito : IProcessadorPagamento
{
    public void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine($"\nProcessando pagamento no credito de {valor}...");
        Console.WriteLine("================================");
        Console.WriteLine("Por favor, aguarde...");
        Console.WriteLine("================================");
        Console.WriteLine("Pagamento Aprovado!");
    }

    public void CancelarPagamento()
    {
        Console.WriteLine("\nCancelando pagamento do cartão de credito...");
        Console.WriteLine("================================");
        Console.WriteLine("Pagamento do cartão Cancelado!");
    }
}