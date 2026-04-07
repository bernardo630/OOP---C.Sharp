using System;
using System.Collections.Generic;

class MainClass {
    private static List<Produto> produtos = new List<Produto>();
    
    public static void Main(string[] args) {
        Console.WriteLine("Aulas Sobre Orientação a Objetos");
        string comandoEscolhido = "S";
        
        do {
            Console.Clear();
            Console.WriteLine("Escolha uma Opção:");
            Console.WriteLine("1 - Cadastrar Produto");
            Console.WriteLine("2 - Listar Produtos");
            Console.WriteLine("S - Sair");
            Console.Write("Opção: ");
            comandoEscolhido = Console.ReadKey().KeyChar.ToString().ToUpper();
            
            switch (comandoEscolhido) {
                case "1":
                    Console.Clear();
                    Console.WriteLine("Cadastro de Produto");
                    Console.Write("Nome do Produto: ");
                    string nomeProduto = Console.ReadLine();
                    Console.Write("Preço do Produto: ");
                    double precoProduto = double.Parse(Console.ReadLine());
                    Produto produto = new Produto(nomeProduto, precoProduto);
                    produtos.Add(produto);
                    Console.WriteLine("Produto Cadastrado com Sucesso!");
                    break;
                    
                case "2":
                    Console.Clear();
                    if (produtos.Count > 0) {
                        Console.WriteLine("Listagem de Produtos");
                        foreach (Produto p in produtos) {  // Corrigido: Produto ao invés de produto
                            Console.WriteLine(p.ObterTexto());
                        }
                        Console.WriteLine("Pressione qualquer tecla para continuar...");
                        Console.ReadKey();
                    } else {
                        Console.WriteLine("Nenhum produto cadastrado.");
                    }
                    break;
                    
                case "S":
                    Console.WriteLine("\nSaindo do programa...");
                    break;
                    
                default:
                    Console.WriteLine("\nOpção inválida. Tente novamente.");
                    break;
            }
        } while (comandoEscolhido != "S");  // <-- LINHA FALTANDO!
    }
}