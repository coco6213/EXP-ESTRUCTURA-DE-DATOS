namespace PrototipoCajaArequipa
{
    // HISTORIAL DE MOVIMIENTOS (lista enlazada doble).
    // Adaptado de ListaDoble (Lab 2). Guarda TODAS las operaciones, también las anuladas.
    // A propósito no tiene métodos para eliminar: un historial que se puede borrar deja de ser confiable.
    public class ListaDobleHistorial
    {
        private NodoDoble? cabeza;
        private NodoDoble? cola;
        private NodoDoble? actualNavegacion;   // cursor para revisar una por una

        public ListaDobleHistorial()
        {
            cabeza = null;
            cola = null;
            actualNavegacion = null;
        }

        public void AgregarFinal(Operacion operacion)
        {
            NodoDoble nuevo = new NodoDoble(operacion);

            if (cabeza == null)
            {
                cabeza = nuevo;
                cola = nuevo;
                actualNavegacion = cabeza;
            }
            else
            {
                // Se conectan las dos flechas: cola -> nuevo y nuevo -> cola.
                cola!.Siguiente = nuevo;
                nuevo.Anterior = cola;
                cola = nuevo;
            }
        }

        public bool EstaVacia()
        {
            return cabeza == null;
        }

        public int Contar()
        {
            int contador = 0;
            NodoDoble? actual = cabeza;

            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }

            return contador;
        }

        // BÚSQUEDA LINEAL: revisa nodo por nodo desde la cabeza y cuenta las comparaciones.
        // Se usa para comparar su costo con el del árbol de búsqueda binaria.
        public Operacion? BuscarPorNumero(string numeroOperacion, out int comparaciones)
        {
            string numero = numeroOperacion.Trim().ToUpper();
            comparaciones = 0;
            NodoDoble? actual = cabeza;

            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato.NumeroOperacion == numero)
                    return actual.Dato;

                actual = actual.Siguiente;
            }

            return null;
        }

        // Recorre desde la cabeza (la primera operación) usando "Siguiente".
        public List<Operacion> ComoListaAdelante()
        {
            List<Operacion> resultado = new List<Operacion>();
            NodoDoble? actual = cabeza;

            while (actual != null)
            {
                resultado.Add(actual.Dato);
                actual = actual.Siguiente;
            }

            return resultado;
        }

        // Recorre desde la cola (la más reciente) usando "Anterior".
        // Solo es posible porque cada nodo guarda una referencia a su anterior.
        public List<Operacion> ComoListaAtras()
        {
            List<Operacion> resultado = new List<Operacion>();
            NodoDoble? actual = cola;

            while (actual != null)
            {
                resultado.Add(actual.Dato);
                actual = actual.Anterior;
            }

            return resultado;
        }

        // ----- Navegación una por una (cursor) -----

        public Operacion? ObtenerActual()
        {
            if (actualNavegacion == null && cabeza != null)
                actualNavegacion = cabeza;

            return actualNavegacion?.Dato;
        }

        // Posición del cursor (1 = la primera operación). Devuelve 0 si la lista está vacía.
        public int PosicionActual()
        {
            int posicion = 1;
            NodoDoble? actual = cabeza;

            while (actual != null)
            {
                if (actual == actualNavegacion)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }

            return 0;
        }

        // Lleva el cursor a una operación concreta (cuando el usuario hace clic en la tabla).
        // Recorre desde la cabeza hasta encontrarla. Devuelve false si no está.
        public bool IrA(string numeroOperacion)
        {
            NodoDoble? actual = cabeza;

            while (actual != null)
            {
                if (actual.Dato.NumeroOperacion == numeroOperacion)
                {
                    actualNavegacion = actual;
                    return true;
                }
                actual = actual.Siguiente;
            }

            return false;
        }

        // Devuelve null si no hay una operación siguiente.
        public Operacion? MoverAdelante()
        {
            if (cabeza == null)
                return null;

            if (actualNavegacion == null)
                actualNavegacion = cabeza;

            if (actualNavegacion.Siguiente == null)
                return null;

            actualNavegacion = actualNavegacion.Siguiente;
            return actualNavegacion.Dato;
        }

        // Devuelve null si no hay una operación anterior.
        public Operacion? MoverAtras()
        {
            if (cabeza == null)
                return null;

            if (actualNavegacion == null)
                actualNavegacion = cabeza;

            if (actualNavegacion.Anterior == null)
                return null;

            actualNavegacion = actualNavegacion.Anterior;
            return actualNavegacion.Dato;
        }
    }
}
