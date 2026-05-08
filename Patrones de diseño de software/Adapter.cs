using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Adapter
    {
        public class ServicioSmsExterno
        {
            public void MandarMensaje(string numero, string texto)
            {
                Console.WriteLine($"SMS enviado a {numero}: {texto}");
            }
        }

        public interface INotificador
        {
            void Enviar(string destino, string mensaje);
        }

        public class SmsAdapter : INotificador
        {
            private readonly ServicioSmsExterno _servicioSms;

            public SmsAdapter(ServicioSmsExterno servicioSms)
            {
                _servicioSms = servicioSms;
            }

            public void Enviar(string destino, string mensaje)
            {
                _servicioSms.MandarMensaje(destino, mensaje);
            }
        }


    }
}
