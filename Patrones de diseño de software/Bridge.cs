using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Bridge
    {
        public interface ICanalEnvio
        {
            void Enviar(string mensaje);
        }

        public class CanalEmail : ICanalEnvio
        {
            public void Enviar(string mensaje)
            {
                Console.WriteLine("Email: " + mensaje);
            }
        }

        public class CanalSms : ICanalEnvio
        {
            public void Enviar(string mensaje)
            {
                Console.WriteLine("SMS: " + mensaje);
            }
        }

        public abstract class Notificacion
        {
            protected ICanalEnvio _canal;

            public Notificacion(ICanalEnvio canal)
            {
                _canal = canal;
            }

            public abstract void Enviar();
        }

        public class RecordatorioCita : Notificacion
        {
            public RecordatorioCita(ICanalEnvio canal) : base(canal) { }

            public override void Enviar()
            {
                _canal.Enviar("Recordatorio de cita dental.");
            }
        }

        public class AlertaPago : Notificacion
        {
            public AlertaPago(ICanalEnvio canal) : base(canal) { }

            public override void Enviar()
            {
                _canal.Enviar("Tiene un pago pendiente.");
            }
        }
    }
}
