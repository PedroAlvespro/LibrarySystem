using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set;}
        public bool Emprestado { get; set; }
        
        public Livro(int id, string titulo, string autor, bool emprestado)
        {
            Id= id;
            Titulo= titulo;
            Autor= autor;
            Emprestado= emprestado;
        }

        //override para que seja modificada posteriormente, tendo sua fla de emprestado ou disponivel mudada.
        public override string ToString()
        {
            return $"{Id}: {Titulo} por {Autor} - {(Emprestado ? "Emprestado" : "Disponível")}";
        }

    }
}
