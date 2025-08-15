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

        public readonly AdmService _service;
        public void MenuAdmController () 
        {
            int opcao;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENU DO ADMININSTRADOR ===");
                Console.WriteLine("1. Logar Admin");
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

                        Adm adm = new Adm(id, nome);
                        _service.AdicionarAdm (adm);
                        break;

                        default:
                        Console.WriteLine("adicione uma opção válida!");
                        break;

                    }

            } while (opcao!=0);

        }
    }
}
