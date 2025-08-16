using LibrarySystem.Models;
using LibrarySystem.Services;
using System;

namespace LibrarySystem.Controller
{
    public class UsuarioController
    {
        public readonly UsuarioService usuarioService = new();

        public UsuarioController(UsuarioService usuarioService)
        {
            usuarioService = usuarioService;
        }

        public void Menu()
        {
            int opcao;

            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU DE USUÁRIOS ===");
                Console.WriteLine("1. Cadastrar usuário");
                Console.WriteLine("2. Listar usuários");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida! Pressione Enter para continuar...");
                    Console.ReadLine();
                    continue;
                }

                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        Console.Write("Escreva o Id do usuário: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Digite o nome do usuário: ");
                        string nome = Console.ReadLine();

                        Console.Write("Digite o email do usuário: ");
                        string email = Console.ReadLine();

                        Usuario novoUsuario = new Usuario(id, nome, email);

                        usuarioService.AdicionarUsuario(novoUsuario);

                        Console.WriteLine("Usuário cadastrado com sucesso!");
                        break;

                    case 2:
                       usuarioService.ObterTodosUsuarios();
                       break;

                    case 0:
                        Console.WriteLine("Saindo do sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione Enter para continuar...");
                    Console.ReadLine();
                }

            } while (opcao != 0);
        }
    }
}
