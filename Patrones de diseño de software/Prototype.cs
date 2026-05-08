using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Prototype
    {
        public class Tratamiento
        {
            public string Nombre { get; set; }
            public decimal Precio { get; set; }
            public int DuracionMinutos { get; set; }

            public Tratamiento Clonar()
            {
                return (Tratamiento)this.MemberwiseClone();
            }
        }
    }
}
