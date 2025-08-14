/*MENU*/
using LibrarySystem.Controller;
using LibrarySystem.Models;
using LibrarySystem.Services;
using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Ir para menu do usuário");
            Console.WriteLine("2. Dizer olá");
            Console.WriteLine("3. Somar dois números");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");

            bool sucesso = int.TryParse(Console.ReadLine(), out opcao);

            if (!sucesso)
            {
                Console.WriteLine("Entrada inválida! Pressione Enter para continuar...");
                Console.ReadLine();
                continue;
            }

           

            switch (opcao)
            {
                case 1:

                    UsuarioController usuario = new UsuarioController();
                    usuario.Menu();
                    break;
                case 2:
                    Console.Write("Digite seu nome: ");
                    string nome = Console.ReadLine();
                    Console.WriteLine($"Olá, {nome}!");
                    break;
                case 3:
                    Console.Write("Digite o primeiro número: ");
                    double num1 = double.Parse(Console.ReadLine());

                    Console.Write("Digite o segundo número: ");
                    double num2 = double.Parse(Console.ReadLine());

                    Console.WriteLine($"Resultado da soma: {num1 + num2}");
                    break;
                case 0:
                    Console.WriteLine("Saindo do programa...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }
}
