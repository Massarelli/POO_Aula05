/*
Exercício 4 — Sistema de Veículos

Cenário

    Uma locadora deseja cadastrar:
        - Carros
        - Motos
        - Caminhões

Classe Base: Veiculo
    Atributos privados
        - marca
        - modelo
        - ano
        - velocidadeAtual

Regras
    Ano
        - mínimo 1950
        - máximo ano atual
    Velocidade
        - não pode ser negativa

Métodos obrigatórios
    - Acelerar(int valor)
    - Frear(int valor)
    - ExibirDados()

Regra:
    velocidade nunca pode ficar negativa

Classes Filhas

    Carro
        Novo atributo:
            - quantidadePortas
            Regra:
            - mínimo 2

    Moto
        Novo atributo:
            - Cilindradas;
        Método:
            - Empinar()
            Regra:
                - só pode empinar acima de 50 km/h
    
    Caminhao
        Novo atributo:
            - capacidadeCarga
            Regra:
                deve ser positiva
        
        Método:
             - CarregarPeso(double peso)
            Regra:
                não ultrapassar capacidade máxima

*/

// Modelo para testes rápidos, sem interface gráfica. O foco é a lógica de classes, herança e regras de negócio.

// using POO_Aula05.Classes;

// try
// {
//     Console.WriteLine("=== TESTANDO O CARRO ===");
//     Carro meuCarro = new Carro("Toyota", "Corolla", 2024, 4);
//     meuCarro.Acelerar(50);
//     meuCarro.ExibirDados();

//     Console.WriteLine("\n=== TESTANDO A MOTO ===");
//     Moto minhaMoto = new Moto("Honda", "CB 500", 2023, 500);
//     minhaMoto.Acelerar(40);
//     minhaMoto.Empinar(); // Deve falhar (vel < 50)
//     minhaMoto.Acelerar(20); // Velocidade vai para 60
//     minhaMoto.Empinar(); // Deve funcionar!
//     minhaMoto.ExibirDados();

//     Console.WriteLine("\n=== TESTANDO O CAMINHÃO ===");
//     Caminhao meuCaminhao = new Caminhao("Volvo", "FH 540", 2022, 10000);
//     meuCaminhao.CarregarPeso(5000); // OK
//     meuCaminhao.CarregarPeso(6000); // Deve dar erro (excede 10.000)
//     meuCaminhao.ExibirDados();

//     Console.WriteLine("\n=== TESTANDO REGRAS GERAIS ===");
//     meuCarro.Frear(100); // Deve zerar, mas não ficar negativo
    
//     // Testando validação de ano (descomente para ver o erro)
//     // Veiculo velharia = new Veiculo("Ford", "T", 1920); 

// }
// catch (ArgumentException ex)
// {
//     Console.WriteLine($"Erro de validação: {ex.Message}");
// }
// catch (Exception ex)
// {
//     Console.WriteLine($"Erro inesperado: {ex.Message}");
// }

// Modelo de menu para cadastro e listagem de veículos, sem interface gráfica. O foco é a lógica de classes, herança, regras de negócio e manipulação de listas.
using POO_Aula05.Classes;

List<Veiculo> frota = new List<Veiculo>();
bool ligado = true;

while (ligado)
{
    Console.WriteLine("\n=== LOCADORA POO_AULA05 ===");
    Console.WriteLine("1. Cadastrar Carro");
    Console.WriteLine("2. Cadastrar Moto");
    Console.WriteLine("3. Cadastrar Caminhão");
    Console.WriteLine("4. Listar Frota");
    Console.WriteLine("5. Remover Veículo");
    Console.WriteLine("6. Dirigir/Interagir");
    Console.WriteLine("0. Sair");
    Console.Write("Escolha: ");
    
    string opcao = Console.ReadLine() ?? throw new ArgumentException("Opção inválida.");

    try
    {
        switch (opcao)
        {
            case "1":
                Console.Write("Marca: "); string mc = Console.ReadLine() ?? throw new ArgumentException("Marca não pode ser vazia.");
                Console.Write("Modelo: "); string md = Console.ReadLine() ?? throw new ArgumentException("Modelo não pode ser vazio.");
                Console.Write("Ano: "); int ano = int.Parse(Console.ReadLine() ?? throw new ArgumentException("Ano inválido."));
                Console.Write("Portas: "); int p = int.Parse(Console.ReadLine() ?? throw new ArgumentException("Número de portas inválido."));
                frota.Add(new Carro(mc, md, ano, p));
                Console.WriteLine("Carro adicionado!");
                break;

            case "2":
                Console.Write("Marca: "); string mmc = Console.ReadLine() ?? throw new ArgumentException("Marca não pode ser vazia.");
                Console.Write("Modelo: "); string mmd = Console.ReadLine() ?? throw new ArgumentException("Modelo não pode ser vazio.");
                Console.Write("Ano: "); int mano = int.Parse(Console.ReadLine() ?? throw new ArgumentException("Ano inválido."));
                Console.Write("Cilindradas: "); int cil = int.Parse(Console.ReadLine() ?? throw new ArgumentException("Cilindradas inválidas."));
                frota.Add(new Moto(mmc, mmd, mano, cil));
                Console.WriteLine("Moto adicionada!");
                break;

            case "3":
                Console.Write("Marca: "); string cmc = Console.ReadLine() ?? throw new ArgumentException("Marca não pode ser vazia.");
                Console.Write("Modelo: "); string cmd = Console.ReadLine() ?? throw new ArgumentException("Modelo não pode ser vazio.");
                Console.Write("Ano: "); int cano = int.Parse(Console.ReadLine() ?? throw new ArgumentException("Ano inválido."));
                Console.Write("Capacidade Carga (kg): "); double cap = double.Parse(Console.ReadLine() ?? throw new ArgumentException("Capacidade de carga inválida."));
                frota.Add(new Caminhao(cmc, cmd, cano, cap));
                Console.WriteLine("Caminhão adicionado!");
                break;

            case "4":
                Console.WriteLine("\n--- VEÍCULOS NA FROTA ---");
                if (frota.Count == 0) Console.WriteLine("Frota vazia.");
                for (int i = 0; i < frota.Count; i++)
                {
                    Console.Write($"ID: {i}");
                    frota[i].ExibirDados();
                }
                break;

            case "5":
                Console.Write("Digite o ID do veículo para remover: ");
                int id = int.Parse(Console.ReadLine() ?? throw new ArgumentException("ID inválido."));
                if (id >= 0 && id < frota.Count)
                {
                    frota.RemoveAt(id);
                    Console.WriteLine("Veículo removido com sucesso!");
                }
                else Console.WriteLine("ID inválido!");
                break;

            case "6":
                if (frota.Count == 0) {
                    Console.WriteLine("Não há veículos para dirigir.");
                    break;
                }

                Console.Write("Digite o ID do veículo que deseja usar: ");
                int idUso = int.Parse(Console.ReadLine() ?? throw new ArgumentException("ID inválido."));

                if (idUso >= 0 && idUso < frota.Count)
                {
                    Veiculo v = frota[idUso];
                    Console.WriteLine($"\nComando para {v.Modelo}: [A]celerar, [F]rear ou [I]nteração Especial?");
                    string acao = Console.ReadLine()?.ToUpper() ?? "";
                    if (acao == "A") {
                        Console.Write("Quanto acelerar? ");
                        v.Acelerar(int.Parse(Console.ReadLine() ?? throw new ArgumentException("Valor inválido.")));
                    }
                    else if (acao == "F") {
                        Console.Write("Quanto frear? ");
                        v.Frear(int.Parse(Console.ReadLine() ?? throw new ArgumentException("Valor inválido.")));
                    }
                    else if (acao == "I") {
                        // AQUI ESTÁ O SEGREDO: Testamos o tipo do objeto
                        if (v is Moto m) {
                            m.Empinar(); // Agora sim ele verifica a velocidade!
                        }
                        else if (v is Caminhao c) {
                            Console.Write("Quanto peso carregar? ");
                            c.CarregarPeso(double.Parse(Console.ReadLine() ?? throw new ArgumentException("Valor inválido.")));
                        }
                        else if (v is Carro) {
                            Console.WriteLine("O carro não tem ação especial, mas é muito confortável!");
                        }
                    }
                }
                else Console.WriteLine("ID inválido!");
                break;

            case "0":
                ligado = false;
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message} - Tente novamente.");
    }
}

