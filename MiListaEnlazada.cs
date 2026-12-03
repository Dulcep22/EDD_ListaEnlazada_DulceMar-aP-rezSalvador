using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnlazada
{
    public class MiListaEnlazada
    {
        //Campos
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        //Constructor 
        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // Propiedades
        public bool EstaVacia => _cantidad == 0;
        public int Cantidad => _cantidad;


        //Método agregar 
        public void Agregar(int numero)
        {
            Nodo nuevo = new Nodo(numero);

            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        //Método insertar
        public void Insertar (int numero, int posicion )
        {
            if (posicion < 0)
            {
                posicion = 0;
            }
            if (posicion >= _cantidad)
            {
                Agregar(numero);
                return;
            }

            Nodo nuevo = new Nodo(numero);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            } 
            else
            {
                Nodo anterior = _inicio;
                for (int i=0; i< posicion -1; i++)
                {
                    anterior = anterior.Siguiente;
                }
                nuevo.Siguiente = anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }
            _cantidad++;
        }

        //Método eliminar 
        public void Eliminar (int posicion)
        {
            if (EstaVacia)
            {
                throw new Exception("La lista esta vacía");
            }
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new Exception("La posición  no es valida");
            }

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
            }
            else
            {
                Nodo anterior = _inicio;
                for (int i = 0; i < posicion -1; i++)
                {
                    anterior = anterior.Siguiente;
                }
                Nodo borrar = anterior.Siguiente;
                anterior.Siguiente = borrar.Siguiente;

                if ( borrar == _fin)
                {
                    _fin = anterior;
                }
            }

            _cantidad--;
        }


        //Método ToString 
        public override string ToString()
        {
            if (EstaVacia)
            {
                return "La lista esta vacía";
            }
            string salida = string.Empty;
            int contador = 0;

            Nodo actual = _inicio;

            for (int i = 0; i < _cantidad; i++)
            {
                salida = salida + $"{actual.Dato} ";
                contador++;

                if (contador > 9)
                {
                    contador = 0;
                    salida += "\n";
                }
                actual = actual.Siguiente;
            }
            return salida;
        }



    }
}
