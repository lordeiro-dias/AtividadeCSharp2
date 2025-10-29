
namespace Atividade1
{
    public abstract class Transporte
    {
        public abstract double CalcularTempoViagem(double distancia);
        public void IniciarViagem()
        {
            Console.WriteLine("Viagem Iniciada...");
        }
    }
}