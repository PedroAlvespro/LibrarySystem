using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class AdmService
    {
        private List<Adm> admin = new(); //cria uma instancia de listas de Adm.
        private List<Livro> livro = new();
        public Boolean AdicionarAdm(Adm adm)
        {
            if(admin.Any(a => a.Id == adm.Id))
            {
                return false;
            }
            if (admin.Any(a => a.Nome == adm.Nome))
            {
                return false;
            }
            admin.Add(adm);
            return true;
        }

        public void AdicionarLivro(Livro livros)
        {
            livro.Add(livros);
        }

        public Boolean LoginAdm(Adm adm)
        {
            return admin.Any(a => a.Id == adm.Id && a.Nome == adm.Nome);
        }
    }
}
