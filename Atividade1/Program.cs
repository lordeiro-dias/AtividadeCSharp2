using System.Linq.Expressions;

namespace Atividade1;

class Program
{
    static void Main(string[] args)
    {
        Carro c = new Carro("Ford", "Fiesta", 2012, 4);
        Moto m = new Moto("Kawasaki", "Ninja", 2000, 150);

        Console.WriteLine(">>>DETALHES DOS VEÍCULOS<<<");
        c.ExibirDetalhes();
        Console.WriteLine();
        m.ExibirDetalhes();
        Console.WriteLine($"Cilindradas: {m.Cilindrada} \n");

        c.Ligar();
        m.Ligar();
        Console.WriteLine();

        Onibus o = new Onibus();
        Aviao a = new Aviao();

        Console.WriteLine(">>>TEMPO DE VIAGEM 2000KM<<<");
        Console.WriteLine($"Onibus: {o.CalcularTempoViagem(2000):F2} Horas");
        Console.WriteLine($"Avião: {a.CalcularTempoViagem(2000):F2} Horas \n");

        Console.WriteLine(">>>ABASTECENDO E VERIFICANDO COMBUSTÍVEL DE VEÍCULOS<<<");
        c.VerificarNivelCombustivel();
        m.VerificarNivelCombustivel();
        c.Abastecer(50.0);
        m.Abastecer(20.0);
        c.VerificarNivelCombustivel();
        m.VerificarNivelCombustivel();

        RelatorioDeFrota rel = new RelatorioDeFrota();
        
        Console.WriteLine("\n>>>RELATORIO DE FROTA<<<");
        rel.Relatorio(c.Modelo);
        rel.Relatorio(m.Modelo);

        DescontoPadrao descp = new DescontoPadrao();
        DescontoFidelidade descf = new DescontoFidelidade();
        Console.WriteLine("\n>>>DESCONTOS EM UMA VIAGEM DE R$5.000<<<");
        Console.WriteLine($"O desconto padrão de 5% deixará a viagem {descp.CalcularDesconto(5000.0)} mais barata!");
        Console.WriteLine($"O desconto de fidelidade de 10% deixará a viagem {descf.CalcularDesconto(5000.0)} mais barata!");
    }
}
