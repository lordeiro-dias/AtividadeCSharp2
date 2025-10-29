
namespace Atividade1
{
    public abstract class Veiculo
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
        public double Gasolina { get; set; }

        public virtual void Ligar() {
            Console.WriteLine($"O veículo {Modelo} está pronto para rodar!");
        }

        public void ExibirDetalhes()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Ano: {Ano}");
        }
    }
}