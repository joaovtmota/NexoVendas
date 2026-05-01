using NexoVendas;
using System.Globalization;

SistemaDAO dao = new SistemaDAO();

bool rodando = true;

while (rodando)
{
    Console.Clear();
    
    Console.WriteLine("=== SISTEMA NEXOVENDAS ===");
    Console.WriteLine("1. Cadastrar Cliente");
    Console.WriteLine("2. Consultar Clientes");
    Console.WriteLine("3. Alterar Cliente");
    Console.WriteLine("4. Cadastrar Produto");
    Console.WriteLine("5. Consultar Produtos");
    Console.WriteLine("6. Alterar Produto");
    Console.WriteLine("7. Realizar Venda (Carrinho)");
    Console.WriteLine("8. Gerar Relatório CSV Geral");
    Console.WriteLine("9. Sair");
    Console.Write("Escolha uma opção: ");

    if (!int.TryParse(Console.ReadLine(), out int opcao))
    {
        Console.WriteLine("\nEntrada inválida! Por favor, digite apenas números.");
        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
        Console.ReadKey();
        continue; 
    }

    switch (opcao)
    {
        case 1:
            Console.Write("Nome do Cliente: ");
            string nome = Console.ReadLine();
            Console.Write("Email do Cliente: ");
            string email = Console.ReadLine();
            
            dao.CadastrarCliente(new Cliente(nome, email));
            break;

        case 2:
            dao.ConsultarClientes();
            break;

        case 3:
            Console.Write("Digite o ID do Cliente que deseja alterar: ");
            
            if (int.TryParse(Console.ReadLine(), out int idAltC))
            {
                Console.WriteLine("(Pressione ENTER para manter o valor atual)");
                
                Console.Write("Novo Nome: ");
                string novoNome = Console.ReadLine();
                
                Console.Write("Novo Email: ");
                string novoEmail = Console.ReadLine();
                
                dao.AlterarCliente(idAltC, novoNome, novoEmail);
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case 4:
            Console.Write("Nome do Produto: ");
            string prod = Console.ReadLine();
            Console.Write("Preço do Produto (Ex: 15,50): ");
            
            if (double.TryParse(Console.ReadLine(), out double preco))
            {
                dao.CadastrarProduto(new Produto(prod, preco));
            }
            else 
            {
                Console.WriteLine("Preço inválido. Use vírgula para centavos.");
            }
            break;

        case 5:
            dao.ConsultarProdutos();
            break;

        case 6:
            Console.Write("Digite o ID do Produto que deseja alterar: ");
            
            if (int.TryParse(Console.ReadLine(), out int idAltP))
            {
                Console.WriteLine("(Pressione ENTER para manter o valor atual)");
                
                Console.Write("Novo Nome do Produto: ");
                string novoProd = Console.ReadLine();
                
                Console.Write("Novo Preço (Ex: 25,90): ");
                string novoPreco = Console.ReadLine(); 
                
                dao.AlterarProduto(idAltP, novoProd, novoPreco);
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;

        case 7:
            Console.WriteLine("\n--- NOVA VENDA ---");
            
            Console.Write("ID do Cliente para iniciar a nota: ");
            
            if (!int.TryParse(Console.ReadLine(), out int idC)) 
            {
                Console.WriteLine("ID inválido.");
                break;
            }

            int idVendaAtual = dao.IniciarVenda(idC);
            
            double valorTotalDaVenda = 0;
            
            bool adicionandoItens = true;

            while (adicionandoItens)
            {
                Console.Write("\nID do Produto [0 para Finalizar | ID Negativo (Ex: -2) para Remover]: ");
                
                int.TryParse(Console.ReadLine(), out int idP);

                if (idP == 0)
                {
                    adicionandoItens = false; 
                }
                else if (idP < 0) 
                {
                    double valorEstornado = dao.RemoverItemVenda(idVendaAtual, Math.Abs(idP));
                    valorTotalDaVenda -= valorEstornado; 
                }
                else 
                {
                    Console.Write("Quantidade: ");
                    
                    if (int.TryParse(Console.ReadLine(), out int qtd) && qtd > 0)
                    {
                        double subtotalItem = dao.AdicionarItemVenda(idVendaAtual, idP, qtd);
                        
                        if (subtotalItem > 0)
                        {
                            valorTotalDaVenda += subtotalItem; 
                        }
                        else
                        {
                            Console.WriteLine("Produto não encontrado.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Quantidade inválida.");
                    }
                }
                
                Console.WriteLine($"=> Total Parcial da Nota: R$ {valorTotalDaVenda.ToString("N2", new CultureInfo("pt-BR"))}");
            }

            dao.FinalizarVenda(idVendaAtual, valorTotalDaVenda);
            break;

        case 8:
            dao.GerarRelatorioCSV();
            break;

        case 9:
            rodando = false;
            Console.WriteLine("Encerrando o sistema...");
            break;

        default:
            Console.WriteLine("Opção não existe no menu.");
            break;
    }

    if (rodando)
    {
        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }
}