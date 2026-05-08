using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Builder
    {
        public class Paciente
        {
            public string Nombre { get; set; }
            public string Telefono { get; set; }
            public int Edad { get; set; }
            public string Genero { get; set; }
        }

        public class PacienteBuilder
        {
            private Paciente _paciente = new Paciente();

            public PacienteBuilder ConNombre(string nombre)
            {
                _paciente.Nombre = nombre;
                return this;
            }

            public PacienteBuilder ConTelefono(string telefono)
            {
                _paciente.Telefono = telefono;
                return this;
            }

            public PacienteBuilder ConEdad(int edad)
            {
                _paciente.Edad = edad;
                return this;
            }

            public PacienteBuilder ConGenero(string genero)
            {
                _paciente.Genero = genero;
                return this;
            }

            public Paciente Build()
            {
                return _paciente;
            }
        }
    }
}
