using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Abstract_Builder
    {
        public class Cita
        {
            public int IdPaciente { get; set; }
            public int IdOdontologo { get; set; }
            public DateTime Fecha { get; set; }
            public string Motivo { get; set; }
        }

        public interface ICitaBuilder
        {
            void AgregarPaciente(int idPaciente);
            void AgregarOdontologo(int idOdontologo);
            void AgregarFecha(DateTime fecha);
            void AgregarMotivo(string motivo);
            Cita ObtenerCita();
        }

        public class CitaNormalBuilder : ICitaBuilder
        {
            private Cita _cita = new Cita();

            public void AgregarPaciente(int idPaciente)
            {
                _cita.IdPaciente = idPaciente;
            }

            public void AgregarOdontologo(int idOdontologo)
            {
                _cita.IdOdontologo = idOdontologo;
            }

            public void AgregarFecha(DateTime fecha)
            {
                _cita.Fecha = fecha;
            }

            public void AgregarMotivo(string motivo)
            {
                _cita.Motivo = motivo;
            }

            public Cita ObtenerCita()
            {
                return _cita;
            }
        }
    }
}
