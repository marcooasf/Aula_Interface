namespace Aula_Interface.ListaInterface.Ex02;

public class Circulo : IFormaGeometrica
{
    public double Raio { get; set; }
    
    public double CalcularArea()
    {
        return Math.PI * (Raio * Raio);
    }

    public double CalcularPerimetro()
    {
        return 2 * Math.PI * Raio;
    }
}