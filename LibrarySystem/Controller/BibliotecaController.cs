using LibrarySystem.Services;

public class BibliotecaController
{
    private readonly BibliotecaService _bibliotecaService;

    public BibliotecaController(BibliotecaService bibliotecaService)
    {
        _bibliotecaService = bibliotecaService;
    }

    public void MenuBibliotecaController()
    {
        int opcao;
        do
        {
            Console.Clear();
            Console.WriteLine("=== MENU DA BIBLIOTECA ===");
            Console.WriteLine("1. Realizar empréstimo de livros");
            Console.WriteLine("2. Listar livros");
            Console.WriteLine("3. Devolver Livros");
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
                    Console.WriteLine("Digite o id do Livro desejado.");
                    int id = int.Parse(Console.ReadLine());
                    _bibliotecaService.EmprestarLivro(id);
                    break;

                case 2:
                    _bibliotecaService.ListarLivros();
                    break;

                case 3:
                    Console.WriteLine("Digite o id do Livro desejado.");
                    int id2 = int.Parse(Console.ReadLine());
                    _bibliotecaService.DevolverLivro(id2);
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

        } while (opcao != 0);
    }
}
