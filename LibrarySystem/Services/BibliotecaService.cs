using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class BibliotecaService
    {
        private List<Livro> livros = new();

        public void AdicionarLivro(Livro livro) => livros.Add(livro);

        public void ListarLivros()
        {
            foreach(var livro in livros)
            {
                Console.WriteLine(livro);
            }
        }

        public void EmprestarLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null) Console.WriteLine("Erro : Livro não encontrado!");
            else if (livro.Emprestado) Console.WriteLine("Operação Não Efetuada : Livro já emprestado.");
            else
            {
                livro.Emprestado = true;
                Console.WriteLine("Operação Efetuada com Sucesso : Livro emprestado.");
            }
        }

        public void DevolverLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null || !livro.Emprestado) Console.WriteLine("Erro : Livro não encontrado ou Livro já emprestado.");
            else
            {
                livro.Emprestado = false;
                Console.WriteLine("Livro devolvido com sucesso.");
            }
        }

    }
}
