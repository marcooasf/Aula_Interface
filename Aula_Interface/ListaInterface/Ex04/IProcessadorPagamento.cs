namespace Aula_Interface.ListaInterface.Ex04;

public interface IProcessadorPagamento
{
    void ProcessarPagamento(decimal valor);
    
    void CancelarPagamento();
}