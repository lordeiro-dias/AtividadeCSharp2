
namespace Atividade1
{
    public class Carro : Veiculo, ICombustivel
    {
        public int QuantidadePortas { get; set; }
        
        public Carro(string marcaConstrutor, string modeloConstrutor, int anoConstrutor, int quantidadePortasConstrutor)
        {
            Marca = marcaConstrutor;
            Modelo = modeloConstrutor;
            Ano = anoConstrutor;
            QuantidadePortas = quantidadePortasConstrutor;
            Gasolina = 25.7;
        }

        public override void Ligar() => Console.WriteLine($"O carro {Modelo} está pronto para rodar!");
        public void Abastecer(double litros)
        {
            Console.WriteLine($"Carro abastecido com {litros} litros de gasolina");
            Gasolina = Gasolina + litros;
        }
        public void VerificarNivelCombustivel() => Console.WriteLine($"{Modelo} está com {Gasolina}L de Combustível");
    }
}