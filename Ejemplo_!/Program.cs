using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaSimple lista = new ListaSimple();
            lista.ingresar("juan");
            lista.ingresar("maria");
            lista.ingresar("yape");
            lista.ingresar("tunki");

        }
    }
}
