using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class UsuarioService
    {
        private List<Usuario> usuarios = new();
        public void AdicionarUsuario(Usuario usuario) => usuarios.Add(usuario);

        public void ObterTodosUsuarios()
        {
            foreach (var usuario in usuarios)
            {
                Console.WriteLine(usuario);
            }
        }


    }
}
