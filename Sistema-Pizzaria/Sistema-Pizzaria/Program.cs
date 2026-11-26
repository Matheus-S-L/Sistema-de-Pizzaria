using System;
using System.Collections.Generic;

namespace Pizzaria.FreddyFazbearPizzeria
{
    internal class Program
    {


        // opções de pizzas salgadas
        static string[] nomesSalgadas = {
            "Pizza Trem Caseirinha da Casa (- Mussarela, calabresa, bacon e catupiry)",
            "Pizza Mussarela",
            "Pizza Calabresa",
            "Pizza Frango"
        };


        static double[] precosSalgadas = { 45.00, 35.00, 38.00, 42.00 };  // Preços das pizzas salgadas

        // pizzas doces
        static string[] nomesDoces = {
            "Pizza Morango",
            "Pizza Brigadeiro",
            "Pizza Prestígio",
            "Pizza Romeu e julieta "
        };

        static double[] precosDoces = { 38.00, 40.00, 36.00, 35.00 }; // preços das pizzas doces


        // esfihas 

        static string[] nomesEsfihas = {
            "Esfiha de carne",
            "Esfiha de Queijo",
            "Esfiha de Calabresa",
            "Esfiha de Frango ",
            "Esfiha Doce de Chocolate"
        };

        static double[] precosEsfihas = { 5.50, 5.50, 6.50, 6.50, 7.00 }; // preços


        // Bebidas

        static string[] nomesBebidas = {
            "Refrigerante Coca-Cola 2L",
            "Refrigerante Guarana 2L",
            "Refrigerante Lata 350ml",
            "Suco Natural Laranja 500ml",
            "Água Mineral, direto da fonte 500ml"
        };

        static double[] precosBebidas = { 14.00, 12.00, 6.00, 9.00, 4.50 }; // preços das bebidas

        // Listas do carrihno para o pedido

        static List<string> carrinhoNomes = new List<string>();
        static List<int> carrinhoQtd = new List<int>();
        static List<double> carrinhoSubtotais = new List<double>();

        static void Main(string[] args)
        {
            int opcao = 0;

            while (opcao != 5)
            {
                Console.Clear();
                Console.WriteLine("             FREDDY FAZBEAR'S PIZZERIA                ");
                Console.WriteLine("1 Fazer Pedido");
                Console.WriteLine("2 - Ver seus Itens selecionados");
                Console.WriteLine("3 - Remover seus Itens do Pedido que vc já selecionou");
                Console.WriteLine("4 - Finalizar Pedido");
                Console.WriteLine("5 - Sair");
                Console.WriteLine("---------------------------------------------------------------");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    opcao = 0;
                }

                switch (opcao)
                {
                    case 1:
                        MenuCategorias();
                        break;
                    case 2:
                        VisualizarPedido();
                        break;
                    case 3:
                        RemoverItem();
                        break;
                    case 4:
                        FinalizarPedido();
                        break;
                    case 5:
                        Console.WriteLine("Encerrando o sistema da Freddy Fazbear's Pizzeria");
                        break;
                    default:
                        Console.WriteLine("Opção errada - Pressione Enter para tentar novamente.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void MenuCategorias()
        {
            int categoria = -1;

            while (categoria != 0)
            {
                Console.Clear();
                Console.WriteLine("         CARDÁPIO - FREDDY FAZBEAR'S PIZZERIA         ");
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine("1 - Pizzas Salgadas (OBSERVAÇÃO PARA A Pizza - Trem Caseirinha da Casa)");
                Console.WriteLine("2 - Pizzas Doces");
                Console.WriteLine("3 - Esfihas");
                Console.WriteLine("4 - Bebidas");
                Console.WriteLine("0 - Voltar ao Menu Inicial");
                Console.WriteLine("------------------------------------------------------");
                Console.Write("Escolha uma das opções: ");


                if (!int.TryParse(Console.ReadLine(), out categoria))
                {
                    categoria = -1;
                }

                switch (categoria)             // switch - case escolher - break parar   - defalt é parecido else lá
                {
                    case 1:
                        ExibirESelecionarProduto("Pizzas Salgadas", nomesSalgadas, precosSalgadas);
                        break;
                    case 2:
                        ExibirESelecionarProduto("Pizzas Doces", nomesDoces, precosDoces);
                        break;
                    case 3:
                        ExibirESelecionarProduto("Efihas", nomesEsfihas, precosEsfihas);
                        break;
                    case 4:
                        ExibirESelecionarProduto("BEBIDAS", nomesBebidas, precosBebidas);
                        break;
                    case 0:
                        break;
                    default:

                        Console.WriteLine("Categoria inválida - Pressione Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }


        static void ExibirESelecionarProduto(string tituloCategoria, string[] nomes, double[] precos)
        {
            int escolha = -1;

            while (escolha != 0)    // laço de repetição
            {
                Console.Clear();
                Console.WriteLine("------------------------------------------------------");
                Console.WriteLine($" CARDÁPIO DE {tituloCategoria}");
                Console.WriteLine("------------------------------------------------------");


                for (int i = 0; i < nomes.Length; i++)                                // executar um bloco de codigo varias vezes de forma controlada
                {
                    Console.WriteLine($"{i + 1} - {nomes[i]}");
                    Console.WriteLine($"    Valor: R$ {precos[i]:F2}");
                    Console.WriteLine("------------------------------------------------------------------------------------");
                }

                Console.WriteLine("0 - Voltar às Categorias");
                Console.Write(" Digite o número do produto desejado: ");

                if (!int.TryParse(Console.ReadLine(), out escolha))
                {
                    Console.WriteLine("Entrada inválida -  Pressione Enter.");
                    Console.ReadLine();
                    escolha = -1;
                    continue;
                }


                if (escolha == 0)
                {
                    break;
                }

                if (escolha >= 1 && escolha <= nomes.Length)
                {
                    int indice = escolha - 1;

                    Console.Write($"Digite a quantidade de '{nomes[indice]}': ");
                    if (int.TryParse(Console.ReadLine(), out int qtd) && qtd > 0)
                    {
                        double subtotal = precos[indice] * qtd;



                        int posExistente = carrinhoNomes.IndexOf(nomes[indice]);
                        if (posExistente != -1)
                        {
                            carrinhoQtd[posExistente] += qtd;
                            carrinhoSubtotais[posExistente] += subtotal;
                        }
                        else
                        {
                            carrinhoNomes.Add(nomes[indice]);
                            carrinhoQtd.Add(qtd);
                            carrinhoSubtotais.Add(subtotal);
                        }

                        Console.WriteLine("Item adicionado ");
                    }
                    else
                    {
                        Console.WriteLine("Quantidade inválida -  Operação cancelada.");
                    }
                }
                else
                {
                    Console.WriteLine("Código de produto inexistente");
                }

                Console.WriteLine("Pressione Enter para continuar");
                Console.ReadLine();
            }
        }

        static void VisualizarPedido()
        {
            Console.Clear();
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("                       ITENS DO PEDIDO - FREDDY FAZBEAR'S                           ");



            if (carrinhoNomes.Count == 0)
            {
                Console.WriteLine("Seu pedido está vazio agora.");
            }
            else
            {
                double totalGeral = 0;

                for (int i = 0; i < carrinhoNomes.Count; i++)      // for = laço lá
                {
                    Console.WriteLine($"{i + 1} - {carrinhoNomes[i]}");
                    Console.WriteLine($"    Quantidade: {carrinhoQtd[i]}x | Subtotal: R$ {carrinhoSubtotais[i]:F2}");
                    Console.WriteLine("------------------------------------------------------------------------------------");
                    totalGeral += carrinhoSubtotais[i];
                }

                Console.WriteLine($"Total do seu Pedido R$ {totalGeral:F2}");
            }

            Console.WriteLine("Pressione Enter para voltar ao menu");
            Console.ReadLine();
        }

        static void RemoverItem()
        {
            Console.Clear();
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("                             REMOVER ITEM DO PEDIDO                                 ");


            if (carrinhoNomes.Count == 0)
            {
                Console.WriteLine("Não tem itens no seu pedido");
                Console.WriteLine("Pressione Enter para voltar");
                Console.ReadLine();
                return;
            }

            for (int i = 0; i < carrinhoNomes.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {carrinhoNomes[i]} (Qtd: {carrinhoQtd[i]}) - R$ {carrinhoSubtotais[i]:F2}");
            }

            Console.WriteLine("0 - Cancelar");
            Console.Write("Digite o número do item que vc deseja remover ");

            if (int.TryParse(Console.ReadLine(), out int itemEscolhido) && itemEscolhido > 0 && itemEscolhido <= carrinhoNomes.Count)
            {
                int indice = itemEscolhido - 1;
                string nomeRemovido = carrinhoNomes[indice];

                carrinhoNomes.RemoveAt(indice);
                carrinhoQtd.RemoveAt(indice);
                carrinhoSubtotais.RemoveAt(indice);

                Console.WriteLine($"Item '{nomeRemovido}' removido com sucesso");
            }
            else if (itemEscolhido != 0)
            {
                Console.WriteLine("Opção inválida!");
            }

            Console.WriteLine("Pressione Enter para voltar ao menu...");
            Console.ReadLine();
        }

        static void FinalizarPedido()
        {
            Console.Clear();
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("                     FINALIZAR PEDIDO - FREDDY FAZBEAR'S                            ");


            if (carrinhoNomes.Count == 0)
            {
                Console.WriteLine("Não é possível finalizar um pedido que está vazio");
                Console.WriteLine("Pressione Enter para voltar");
                Console.ReadLine();
                return;
            }

            double total = 0;
            for (int i = 0; i < carrinhoNomes.Count; i++)
            {
                Console.WriteLine($"{carrinhoQtd[i]}x {carrinhoNomes[i]} -> R$ {carrinhoSubtotais[i]:F2}");
                total += carrinhoSubtotais[i];
            }

            Console.WriteLine("------------------------------------------------------------------------------------");
            Console.WriteLine($"Valor total que você irá pagar é: R$ {total:F2}");


            int pgto = 0;
            while (pgto < 1 || pgto > 4)
            {
                Console.WriteLine("Escolha a forma de pagamento");
                Console.WriteLine("1 - Dinheiro");
                Console.WriteLine("2 - Cartão de Débito");
                Console.WriteLine("3 - Cartão de Crédito");
                Console.WriteLine("4 - PIX");
                Console.Write("Opção: ");

                if (!int.TryParse(Console.ReadLine(), out pgto) || pgto < 1 || pgto > 4)
                {
                    Console.WriteLine("Forma de pagamento inválida - Tente novamente.");
                    pgto = 0;
                }
            }

            if (pgto == 1)
            {
                Console.Write("Precisa de troco para quanto? ");
                if (double.TryParse(Console.ReadLine(), out double valorPago) && valorPago > total)
                {
                    Console.WriteLine($"Troco a levar: R$ {(valorPago - total):F2}");
                }
                Console.WriteLine("Pagamento selecionado: Dinheiro.");
            }
            else if (pgto == 2)
            {
                Console.WriteLine("Pagamento selecionado: Cartão de Débito .");
            }
            else if (pgto == 3)
            {
                Console.WriteLine("Pagamento selecionado: Cartão de Crédito.");
            }
            else if (pgto == 4)
            {
                Console.WriteLine("Pagamento selecionado: PIX (Chave Telefone: 13-997979913).");
            }

            Console.WriteLine("Pedido confirmado na Freddy Fazbear's Pizzeria.");

            // Limpa o carrinho para o próximo atendimento
            carrinhoNomes.Clear();

            carrinhoQtd.Clear();
            carrinhoSubtotais.Clear();

            Console.WriteLine("Pressione Enter para voltar ao menu inicial...");
            Console.ReadLine();


            
        }
    }
}