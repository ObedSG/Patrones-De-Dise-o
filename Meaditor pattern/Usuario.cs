using Meaditor_pattern;

namespace PatronesDiseño;

public class Usuario
{
    public string Nombre { get; set; }
    private readonly IChatMediador mediador;

    public Usuario(string nombre, IChatMediador elmediador)
    {
        Nombre = nombre;
        mediador = elmediador;
        mediador.RegistrarUsuario(this);

    }


    public void enviarMensaje(Usuario receptor, string msj)
    {
        Console.WriteLine($"{this.Nombre} esta enviando mensaje a {receptor.Nombre} el cual es: {msj}");
        mediador.EnviarMensaje(msj, this.Nombre, receptor.Nombre);
    }

    public void recibirMensaje(string emisor, string msj)
    {
        Console.WriteLine("la persona " + (emisor) + " envio este mensaje : "+(msj));
        HistorialMensajes.Add($"{emisor} envio el msj: {msj}");

    }

    private List<String> HistorialMensajes = new();

    public void verMensajes()
    {
        foreach (var mensajes in HistorialMensajes)
            Console.WriteLine($"Oye {this.Nombre}, {mensajes}");
    }
}
