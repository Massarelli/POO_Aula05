namespace POO_Aula05.Classes;

public class Veiculo
{
    // Atributos Privados (Ninguém fora desta classe toca neles)
    private string _marca;
    private string _modelo;
    private int _ano;
    private int _velocidadeAtual;

    // Propriedades Públicas (Acesso controlado)
    public string Marca { get => _marca; }
    /*
    => substitui o get tradicional, onde teríamos:
    public string Marca
    {
        get { return _marca; }
    }
    O => é uma forma mais enxuta de escrever um get simples, onde só retornamos o valor do campo. Ele é equivalente a escrever o get tradicional, mas com menos código. É importante lembrar que isso só funciona para propriedades que não precisam de lógica adicional no get ou set, ou seja, quando queremos apenas retornar o valor do campo privado.
    
    */
    public string Modelo { get => _modelo; }
    public int Ano { get => _ano; }
    public int VelocidadeAtual { get => _velocidadeAtual; }

    public Veiculo(string marca, string modelo, int ano)
    {
        _marca = marca;
        _modelo = modelo;

        // Regra do Ano: mínimo 1950 e máximo ano atual
        int anoAtual = DateTime.Now.Year;
        if (ano < 1950 || ano > anoAtual)
        {
            throw new ArgumentException($"Ano inválido! O ano deve ser entre 1950 e {anoAtual}.");
        }
        _ano = ano;
        
        _velocidadeAtual = 0;
    }

    public void Acelerar(int valor)
    {
        if (valor > 0)
        {
            _velocidadeAtual += valor;
            Console.WriteLine($"{_marca} {_modelo} acelerou para {_velocidadeAtual} km/h.");
        }
    }

    public void Frear(int valor)
    {
        if (valor > 0)
        {
            _velocidadeAtual -= valor;
            
            // Regra: velocidade nunca pode ser negativa
            if (_velocidadeAtual < 0)
            {
                _velocidadeAtual = 0;
            }
            
            Console.WriteLine($"{_marca} {_modelo} freou para {_velocidadeAtual} km/h.");
        }
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine($"\n--- FICHA TÉCNICA ---");
        Console.WriteLine($"Veículo: {_marca} {_modelo}");
        Console.WriteLine($"Ano: {_ano}");
        Console.WriteLine($"Velocidade: {_velocidadeAtual} km/h");
    }

    // Método auxiliar para as filhas alterarem a velocidade de forma controlada
    // Já que o campo é private, as filhas usarão este método público se precisarem
    public void DefinirVelocidade(int novaVelocidade)
    {
        if (novaVelocidade >= 0)
        {
            _velocidadeAtual = novaVelocidade;
        }
    }
}