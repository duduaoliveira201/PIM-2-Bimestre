using System;

namespace PIM.Application
{
    /// <summary>
    /// Programa principal do PIM 2025 - Projeto Integrado Multidisciplinar
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PIM 2025 - Projeto Integrado Multidisciplinar ===");
            Console.WriteLine("Bem-vindo ao projeto universitário!");
            Console.WriteLine("Desenvolvido por: duduaoliveira201");
            Console.WriteLine();
            
            // TODO: Implementar funcionalidades específicas do projeto
            ExibirMenu();
        }
        
        /// <summary>
        /// Exibe o menu principal da aplicação
        /// </summary>
        static void ExibirMenu()
        {
            bool continuar = true;
            
            while (continuar)
            {
                Console.WriteLine("===== MENU PRINCIPAL =====");
                Console.WriteLine("1. Opção 1 (a implementar)");
                Console.WriteLine("2. Opção 2 (a implementar)");
                Console.WriteLine("3. Opção 3 (a implementar)");
                Console.WriteLine("0. Sair");
                Console.WriteLine("========================");
                Console.Write("Escolha uma opção: ");
                
                string? opcao = Console.ReadLine();
                
                switch (opcao)
                {
                    case "1":
                        Console.WriteLine("Opção 1 selecionada - A implementar");
                        break;
                    case "2":
                        Console.WriteLine("Opção 2 selecionada - A implementar");
                        break;
                    case "3":
                        Console.WriteLine("Opção 3 selecionada - A implementar");
                        break;
                    case "0":
                        Console.WriteLine("Encerrando o programa...");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        break;
                }
                
                if (continuar)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}
