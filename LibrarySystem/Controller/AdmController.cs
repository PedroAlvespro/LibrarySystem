using LibrarySystem.Models;
using LibrarySystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Controller
{
    public class AdmController
    {
        public readonly AdmService _service = new();
        public readonly BibliotecaService _bibiotecaService = new();

        private readonly BibliotecaService _bibliotecaService;

        public AdmController(AdmService service, BibliotecaService bibliotecaService)
        {
            _service = service;
            _bibliotecaService = bibliotecaService;
        }
        public void MenuAdmController () 
        {
            int opcao;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU DO ADMININSTRADOR ===");
                Console.WriteLine("1. Cadastrar Admin");
                Console.WriteLine("2. Logar Admin e Cadastrar Livro.");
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
                 
                        Console.WriteLine("Digite seu nome");
                        string nome = Console.ReadLine();

                        Console.WriteLine("Digite seu ID");
                        int id = int.Parse(Console.ReadLine());

                        Adm admin = new Adm(id, nome);


                        if (_service.AdicionarAdm(admin))
                            Console.WriteLine(" Administrador cadastrado com sucesso!");
                        else
                            Console.WriteLine(" Administrador já existe (mesmo ID ou Nome).");
                        break;

                        case 2:
                        Console.WriteLine("Digite seu nome");
                        string nomead = Console.ReadLine();

                        Console.WriteLine("Digite seu ID");
                        int idd = int.Parse(Console.ReadLine());

                        Adm adm2 = new Adm(idd, nomead);
                        var auth = _service.LoginAdm (adm2);
                        if (auth)
                        {

                            Console.Write("Escreva o Id do Livro: ");
                            int idl = int.Parse(Console.ReadLine());

                            Console.Write("Digite o titulo livro: ");
                            string titulo = Console.ReadLine();

                            Console.Write("Digite o nome do autor: ");
                            string nomeautor = Console.ReadLine();

                            bool emprestado = false;

                            Livro livro = new Livro(idl, titulo, nomeautor, emprestado);

                            _bibiotecaService.AdicionarLivro(livro);

                            Console.WriteLine("Livro cadastrado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Login inválido! Nome ou ID incorretos.");
                        }

                        Console.WriteLine();

                        break;

                        default:
                        Console.WriteLine("adicione uma opção válida!");
                        break;

                    }

            } while (opcao!=0);

        }
    }
}
