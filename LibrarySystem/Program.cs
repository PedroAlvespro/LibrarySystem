/*MENU*/
using LibrarySystem.Controller;
using LibrarySystem.Services;

class Program
{
    static void Main()
    {
        // Criar instâncias únicas dos serviços
        BibliotecaService bibliotecaService = new BibliotecaService();
        AdmService admService = new AdmService();
        UsuarioService usuarioService = new UsuarioService();

        // Passar os serviços para os controllers
        UsuarioController usuario = new UsuarioController(usuarioService);
        BibliotecaController bibliotecaController = new BibliotecaController(bibliotecaService);
        AdmController admController = new AdmController(admService, bibliotecaService);

        int opcao;
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Ir para menu do usuário");
            Console.WriteLine("2. Ir para menu da biblioteca");
            Console.WriteLine("3. Ir para menu do administrador");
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
                    usuario.Menu();
                    break;
                case 2:
                    bibliotecaController.MenuBibliotecaController();
                    break;
                case 3:
                    admController.MenuAdmController();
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
