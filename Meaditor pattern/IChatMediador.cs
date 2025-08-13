using PatronesDiseño;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meaditor_pattern
{
    public interface IChatMediador
    {
        public void RegistrarUsuario(Usuario usuario);
        public void EnviarMensaje(string msj, string emisor, string receptor);
    }
}
