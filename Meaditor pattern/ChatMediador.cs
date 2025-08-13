using PatronesDiseño;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meaditor_pattern
{
    public class ChatMediador : IChatMediador

    {
        private string Nombre { get; set; }
        private readonly Dictionary<string,Usuario> listaUsuarios =new();


        public void RegistrarUsuario(Usuario usuario)
        {
            if (!listaUsuarios.ContainsKey(usuario.Nombre))
            {
                listaUsuarios.Add(usuario.Nombre, usuario);
                Console.WriteLine($"Usuario {usuario.Nombre} se registro exitosamente");
            }
            else
            {
                Console.WriteLine("....");
            }

        }

        public void EnviarMensaje(string msj, string emisor, string receptor)
        {
            if (listaUsuarios.ContainsKey(emisor)  && listaUsuarios.ContainsKey(receptor))
            {
                listaUsuarios[receptor].recibirMensaje(emisor, msj);
            }
            else
            {
                               Console.WriteLine("El usuario no existe");
            }
            

        }

       
    }
}
