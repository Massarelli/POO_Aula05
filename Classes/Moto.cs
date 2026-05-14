namespace POO_Aula05.Classes;

public class Moto : Veiculo
{
    public int Cilindradas { get; }

    public Moto(string marca, string modelo, int ano, int cilindradas) 
        : base(marca, modelo, ano)
    {
        Cilindradas = cilindradas;
    }

    public void Empinar()
    {
        // Lembra que VelocidadeAtual é public get na classe Veiculo?
        // Podemos ler o valor dela aqui sem problemas!
        if (VelocidadeAtual > 50)
        {
            Console.WriteLine($"A moto {Modelo} está empinando! GRAU!");
        }
        else
        {
            Console.WriteLine($"Velocidade insuficiente ({VelocidadeAtual} km/h). Você precisa estar acima de 50 km/h para empinar com segurança.");
        }
    }

    // Sobrescrevendo para mostrar as cilindradas
    public override void ExibirDados()
    {
        base.ExibirDados();
        Console.WriteLine($"Cilindradas: {Cilindradas}cc");
    }
}