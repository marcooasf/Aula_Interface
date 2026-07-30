namespace Aula_Interface.ListaInterface.Ex02;

public class Triangulo : IFormaGeometrica
{
    public double Largura { get; set; }
    public double Altura { get; set; }
    
    public double CalcularArea()
    {
        return (Largura * Altura) / 2;
    }

    public double CalcularPerimetro()
    {
        return 0.5 * Largura * Altura;
    }
}