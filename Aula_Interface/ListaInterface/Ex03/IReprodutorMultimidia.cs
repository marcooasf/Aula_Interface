namespace Aula_Interface.ListaInterface.Ex03;

public interface IReprodutorMultimidia
{
    void Play();

    void Pause();

    void Stop();

    void Avancar(int segundos);
}