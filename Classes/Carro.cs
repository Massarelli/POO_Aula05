namespace POO_Aula05.Classes;

// A palavra reservada : indica que Carro HERDA de Veiculo
public class Carro : Veiculo
{
    // Atributo específico do carro
    public int QuantidadePortas { get; }

    // O construtor recebe tudo e usa o ": base" para enviar o que é da mãe
    public Carro(string marca, string modelo, int ano, int quantidadePortas) 
        : base(marca, modelo, ano)
    {
        // Validação da regra específica do Carro
        if (quantidadePortas < 2)
        {
            throw new ArgumentException("Um carro deve ter no mínimo 2 portas.");
        }

        QuantidadePortas = quantidadePortas;
    }

    // Vamos sobrescrever o ExibirDados para incluir as portas
    /* Nota: Para isso funcionar, o método na classe Veiculo precisa ser "virtual"
    é possível não usar o virtual, mas aí não conseguimos chamar o método da mãe e teríamos que reescrever tudo aqui, inclusive os dados básicos do veículo. Com o virtual, podemos usar o "base.ExibirDados()" para mostrar os dados da mãe e depois adicionar o que é específico do carro.
    Outro problema seria utilizar um método public sem virtual: nesse caso, o método da mãe não seria sobrescrito, e se chamássemos ExibirDados() em um objeto do tipo Carro, ele usaria o método da mãe, ignorando o nosso método específico do carro. Com o virtual e override, garantimos que o método correto seja chamado, mesmo que a referência seja do tipo mãe.
    */
    public override void ExibirDados()
    {
        // Chamamos o método da mãe para mostrar os dados básicos
        base.ExibirDados();
        // Adicionamos o dado específico do carro
        Console.WriteLine($"Portas: {QuantidadePortas}");
    }
}