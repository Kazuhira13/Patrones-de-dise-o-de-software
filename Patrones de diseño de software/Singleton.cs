using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Singleton
    {
        public class ConfiguracionSistema
        {
            private static ConfiguracionSistema _instancia;

            public string NombreSistema { get; set; }

            private ConfiguracionSistema()
            {
                NombreSistema = "Clínica Dental";
            }

            public static ConfiguracionSistema Instancia
            {
                get
                {
                    if (_instancia == null)
                    {
                        _instancia = new ConfiguracionSistema();
                    }

                    return _instancia;
                }
            }
        }
    }
}
