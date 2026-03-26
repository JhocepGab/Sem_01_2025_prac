using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo__
{
    internal class Nodo
    {
        public string valor { get; set; }
        public Nodo Siguiente;
        public Nodo(string nombre)
        {
            valor = nombre;
            Siguiente = null;
        }
        public Nodo()
        {
        }
    }
}
