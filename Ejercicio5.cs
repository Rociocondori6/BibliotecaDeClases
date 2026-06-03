using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDeClases
{
    public interface INotificable
    {
        void EnviarMensaje(string texto);
        void Resetear();
    }
    public class CorreElectronico : INotificable
    {
        public void EnviarMensaje(string texto)
        {
            Console.WriteLine($"Enviando mail: {texto}");
        }
        public void Resetear()
        {
            Console.WriteLine("Historial de correos electrónicos.");
        }
    }
}
