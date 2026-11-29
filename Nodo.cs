using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada
{
    public class Nodo
    {
        //Atributos o Campos
        public int Dato { get; set;}
        public Nodo Siguiente { get; set;}

        //Constructor
        public Nodo (int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
