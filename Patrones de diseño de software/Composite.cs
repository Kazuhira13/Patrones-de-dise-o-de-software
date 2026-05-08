using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Patrones_de_diseño_de_software
{
    class Composite
    {
        public abstract class ElementoMenu
        {
            public string Nombre { get; set; }

            public abstract void Mostrar();
        }

        public class OpcionMenu : ElementoMenu
        {
            public override void Mostrar()
            {
                Console.WriteLine("Opción: " + Nombre);
            }
        }

        public class GrupoMenu : ElementoMenu
        {
            private List<ElementoMenu> _elementos = new List<ElementoMenu>();

            public void Agregar(ElementoMenu elemento)
            {
                _elementos.Add(elemento);
            }

            public override void Mostrar()
            {
                Console.WriteLine("Grupo: " + Nombre);

                foreach (var elemento in _elementos)
                {
                    elemento.Mostrar();
                }
            }
        }
    }
}
