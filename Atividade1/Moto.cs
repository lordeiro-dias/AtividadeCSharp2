
namespace Atividade1
{
    public class Moto : Veiculo, ICombustivel
    {
        public int Cilindrada { get; set; }
        public Moto(string marcaConstrutor, string modeloConstrutor, int anoConstrutor, int cilidradaConstrutor)
        {
            Marca = marcaConstrutor;
            Modelo = modeloConstrutor;
            Ano = anoConstrutor;
            Cilindrada = cilidradaConstrutor;
            Gasolina = 46.7;
        }

        public override void Ligar() => Console.WriteLine($"A moto {Modelo} de {Cilindrada}cc está pronta!");

        public void Abastecer(double litros)
        {
            Console.WriteLine($"Moto abastecida com {litros} litros de gasolina");
            Gasolina = Gasolina + litros;
        }

        public void VerificarNivelCombustivel() => Console.WriteLine($"{Modelo} está com {Gasolina}L de Combustível");
    }
}