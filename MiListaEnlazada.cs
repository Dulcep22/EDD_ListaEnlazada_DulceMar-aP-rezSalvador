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

        

        //Método llenar 

        public void Llenar(int cantidad, int minimo, int maximo)
        {
            Random oRandom = new Random();
            for (int i =0; i < cantidad; i++)
            {
                Agregar(oRandom.Next(minimo, maximo));
            }
        }

        // Método Limpiar

        public void Limpiar()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // Método cambiar por posición
        public void Cambiar(int numero, int posicion)
        {
            if (EstaVacia)
            {
                throw new Exception("La lista esta vacía");
            }
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new Exception("La posición no es valida");
            }
            Nodo actual = _inicio;
            for(int i=0; i < posicion; i++)
            {
                actual= actual.Siguiente;
            }
            actual.Dato = numero;
        }


        //Método eliminar 
        public void Eliminar(int posicion)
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
                for (int i = 0; i < posicion - 1; i++)
                {
                    anterior = anterior.Siguiente;
                }
                Nodo borrar = anterior.Siguiente;
                anterior.Siguiente = borrar.Siguiente;

                if (borrar == _fin)
                {
                    _fin = anterior;
                }
            }

            _cantidad--;
        }


        //Método eliminar valor
        public bool EliminarValor(int valor)
        {
            Nodo anterior = null;
            Nodo actual = _inicio;

            while (actual != null && actual.Dato != valor)
            {
                anterior = actual;
                actual = actual.Siguiente;
            }
            if (actual == null)
            {
                return false;
            }
            if (anterior == null)
            {
                _inicio = actual.Siguiente;
                    if (_inicio == null)
                {
                    _fin = null;
                }
            }
            else
            {
                anterior.Siguiente = actual.Siguiente;
                if (actual == _fin)
                {
                    _fin = anterior;
                }
            }
            _cantidad--;
            return true;
        }

        // Método es par
        public bool EsPar(int n)
        {
            if (n % 2 == 0)
            {
                return true;
            }
            return false;
        }

        // Método obtener pares
        public MiListaEnlazada ObtenerPares()
        {
            var listaPares = new MiListaEnlazada();
            for (Nodo actual = _inicio; actual !=null; actual = actual.Siguiente)
            {
                if (EsPar(actual.Dato))
                {
                    listaPares.Agregar(actual.Dato);
                }
            }

            return listaPares;
           
        }

        //Método es primo
        public bool EsPrimo(int n)
        {
            if (n < 2)
            {
                return false;
            }

            for (long i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    return false;

                }
            }
            return true;
        }

        // Método obtener primos
        public MiListaEnlazada ObtenerPrimos()
        {
            var listaPrimos = new MiListaEnlazada();
            for (Nodo actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                if (actual.Dato == 1) { continue; }
                if (EsPrimo(actual.Dato))
                {
                    listaPrimos.Agregar(actual.Dato);
                }
            }

            return listaPrimos;

        }


        //Busqueda secuencial
        public int BusquedaSecuencial (int valor)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor) 
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        //Busqueda secuencial mejorada
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones)
        {
            Nodo actual = _inicio;
            int posicion = 0;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                {
                    return posicion;
                }
                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // Metodo BuscarTodos
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();

            Nodo actual = _inicio;
            int posicion = 0;
            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    posiciones.Agregar(posicion);
                }
                actual = actual.Siguiente;
                posicion++;
            }

            return posiciones;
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
