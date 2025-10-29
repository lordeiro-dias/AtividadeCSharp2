
namespace Atividade1
{
    public class DescontoFidelidade : DescontoViagem
    {
        public override double CalcularDesconto(double valor) => valor * 0.1;
    }
}