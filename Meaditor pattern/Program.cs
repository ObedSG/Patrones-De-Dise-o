using Meaditor_pattern;
using System;

namespace PatronesDiseño;

class Program
{
    public static void Main()
    {
     
        IChatMediador elMediador = new ChatMediador();

        Usuario Ana = new Usuario("Ana", elMediador);
        Usuario Juan = new Usuario("Juan", elMediador);

        Ana.enviarMensaje(Juan, "hola como estas"); Console.WriteLine();
        Ana.enviarMensaje(Juan, "te acuerdas de mi?"); Console.WriteLine();
        Juan.enviarMensaje(Ana, "Hola Ana, si me acuerdo de ti, estoy bien gracias, y tu?"); Console.WriteLine();

        Juan.verMensajes();



    }

        
}