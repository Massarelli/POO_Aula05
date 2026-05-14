namespace POO_Aula05.Classes;

public class Caminhao : Veiculo
{
    // Atributos específicos
    public double CapacidadeCarga { get; }
    private double _cargaAtual;

    public double CargaAtual { get => _cargaAtual; }

    public Caminhao(string marca, string modelo, int ano, double capacidadeCarga) 
        : base(marca, modelo, ano)
    {
        // Regra: Capacidade deve ser positiva
        if (capacidadeCarga <= 0)
        {
            throw new ArgumentException("A capacidade de carga deve ser maior que zero.");
        }
        CapacidadeCarga = capacidadeCarga;
        _cargaAtual = 0; // Começa vazio
    }

    public void CarregarPeso(double peso)
    {
        if (peso <= 0)
        {
            Console.WriteLine("O peso para carregar deve ser maior que zero.");
            return;
        }

        // Regra: não ultrapassar capacidade máxima
        if (_cargaAtual + peso > CapacidadeCarga)
        {
            Console.WriteLine($"Operação negada! O peso de {peso}kg excede a capacidade máxima de {CapacidadeCarga}kg.");
        }
        else
        {
            _cargaAtual += peso;
            Console.WriteLine($"Carga de {peso}kg adicionada com sucesso. Carga atual: {_cargaAtual}kg.");
        }
    }

    public override void ExibirDados()
    {
        base.ExibirDados();
        Console.WriteLine($"Capacidade Total: {CapacidadeCarga}kg");
        Console.WriteLine($"Carga Atual: {_cargaAtual}kg");
    }
}