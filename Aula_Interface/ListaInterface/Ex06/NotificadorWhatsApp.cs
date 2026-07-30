namespace Aula_Interface.ListaInterface.Ex06;

public class NotificadorWhatsApp : INotificador
{
    public void EnviarMensagem(string destinatario, string mensagem)
    {
        Console.WriteLine($"{mensagem} \n{destinatario} contamos com a sua presença!\nPodem confirmar sua presença respondendo este WhatsApp.");
    }
}