using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Factory_Method
    {
        public interface INotificador
        {
            void Enviar(string mensaje);
        }

        public class NotificadorEmail : INotificador
        {
            public void Enviar(string mensaje)
            {
                Console.WriteLine("Enviando email: " + mensaje);
            }
        }

        public class NotificadorSMS : INotificador
        {
            public void Enviar(string mensaje)
            {
                Console.WriteLine("Enviando SMS: " + mensaje);
            }
        }

        public abstract class NotificadorFactory
        {
            public abstract INotificador CrearNotificador();
        }

        public class EmailFactory : NotificadorFactory
        {
            public override INotificador CrearNotificador()
            {
                return new NotificadorEmail();
            }
        }

        public class SmsFactory : NotificadorFactory
        {
            public override INotificador CrearNotificador()
            {
                return new NotificadorSMS();
            }
        }
    }
}
