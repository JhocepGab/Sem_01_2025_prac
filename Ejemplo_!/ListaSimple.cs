using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo__
{
    internal class ListaSimple
    {
        private Nodo cabeza;
        public void ingresar(string nombre)
        {
            Nodo nuevo = new Nodo();
            nuevo.valor = nombre;
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente!=null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
            }
        }
        public void Mostrar()
        {
            Nodo temporal = cabeza;
            while (temporal != null)
            { 
                Console.WriteLine(temporal.valor);
                temporal = temporal.Siguiente;
            }
        }
        public void eliminar(string elemento)
        {
            Nodo temporal=cabeza;
            Nodo anterior = null;
            while (temporal != null)
            {
                if (temporal.valor == elemento)
                {
                    if (temporal == cabeza)
                    {
                        temporal = temporal.Siguiente;
                    }
                    else
                    {
                        anterior.Siguiente = temporal.Siguiente;
                    }
                }
                anterior=temporal;
                temporal=temporal.Siguiente;
            }
        }
    }
}