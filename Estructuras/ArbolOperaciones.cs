namespace PrototipoCajaArequipa
{
    // Nodo del árbol: la operación y dos referencias, a su hijo izquierdo y a su hijo derecho.
    public class NodoArbol
    {
        public Operacion Dato { get; }
        public NodoArbol? Izquierdo { get; set; }
        public NodoArbol? Derecho { get; set; }

        public NodoArbol(Operacion dato)
        {
            Dato = dato;
        }
    }

    // ÁRBOL DE BÚSQUEDA BINARIA ordenado por número de operación.
    // Regla: a la izquierda van los números menores y a la derecha los mayores.
    // Así, en cada comparación se descarta una rama completa y no hace falta recorrer todo.
    // Contiene TODAS las operaciones registradas (también las revertidas) para poder consultarlas.
    //
    // Problema de los números correlativos (001, 002, 003...): si llegan en orden, cada número nuevo
    // es mayor que todos y se cuelga siempre a la derecha. El árbol se vuelve una "escalera" y buscar
    // sería tan lento como revisar uno por uno. Solución: si el árbol queda demasiado alto,
    // se REORGANIZA poniendo el número del medio como raíz (árbol equilibrado).
    public class ArbolOperaciones
    {
        private NodoArbol? raiz;
        private int cantidad;
        private int reorganizaciones;

        public int Cantidad
        {
            get { return cantidad; }
        }

        public int Reorganizaciones
        {
            get { return reorganizaciones; }
        }

        // Compara números de operación. Si los dos son solo dígitos, el más corto es el menor
        // (así "999" va antes que "1000"); si no, se comparan como texto.
        public static int Comparar(string a, string b)
        {
            if (a.Length != b.Length && a.All(char.IsDigit) && b.All(char.IsDigit))
                return a.Length.CompareTo(b.Length);

            return string.CompareOrdinal(a, b);
        }

        // Inserta bajando por el árbol hasta encontrar un lugar libre.
        // Devuelve false si el número ya existe (no se permiten duplicados).
        public bool Insertar(Operacion operacion)
        {
            NodoArbol nuevo = new NodoArbol(operacion);
            int profundidad = 1;   // nivel donde queda el nodo nuevo

            if (raiz == null)
            {
                raiz = nuevo;
                cantidad++;
                return true;
            }

            NodoArbol actual = raiz;

            while (true)
            {
                profundidad++;
                int comparacion = Comparar(operacion.NumeroOperacion, actual.Dato.NumeroOperacion);

                if (comparacion == 0)
                    return false;   // número repetido

                if (comparacion < 0)
                {
                    if (actual.Izquierdo == null) { actual.Izquierdo = nuevo; break; }
                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null) { actual.Derecho = nuevo; break; }
                    actual = actual.Derecho;
                }
            }

            cantidad++;

            // Si el nodo nuevo quedó demasiado abajo, el árbol se está volviendo una escalera.
            if (profundidad > AlturaPermitida())
                Reorganizar();

            return true;
        }

        // Altura máxima aceptada: el doble de la altura ideal (más uno de margen).
        private int AlturaPermitida()
        {
            return 2 * (int)Math.Ceiling(Math.Log2(cantidad + 1)) + 1;
        }

        // Reorganiza el árbol: toma los nodos en orden y pone el del MEDIO como raíz,
        // luego hace lo mismo con cada mitad. El resultado es un árbol equilibrado.
        public void Reorganizar()
        {
            List<NodoArbol> nodos = new List<NodoArbol>();
            NodosEnOrden(raiz, nodos);
            raiz = Construir(nodos, 0, nodos.Count - 1);
            reorganizaciones++;
        }

        private void NodosEnOrden(NodoArbol? nodo, List<NodoArbol> nodos)
        {
            if (nodo == null)
                return;

            NodosEnOrden(nodo.Izquierdo, nodos);
            nodos.Add(nodo);
            NodosEnOrden(nodo.Derecho, nodos);
        }

        private NodoArbol? Construir(List<NodoArbol> nodos, int inicio, int fin)
        {
            if (inicio > fin)
                return null;

            int medio = (inicio + fin) / 2;
            NodoArbol nodo = nodos[medio];
            nodo.Izquierdo = Construir(nodos, inicio, medio - 1);
            nodo.Derecho = Construir(nodos, medio + 1, fin);
            return nodo;
        }

        // Busca un número y cuenta cuántas comparaciones hizo (para medir la eficiencia).
        public Operacion? Buscar(string numeroOperacion, out int comparaciones)
        {
            string numero = numeroOperacion.Trim().ToUpper();
            comparaciones = 0;
            NodoArbol? actual = raiz;

            while (actual != null)
            {
                comparaciones++;
                int comparacion = Comparar(numero, actual.Dato.NumeroOperacion);

                if (comparacion == 0)
                    return actual.Dato;

                actual = comparacion < 0 ? actual.Izquierdo : actual.Derecho;
            }

            return null;
        }

        public Operacion? Buscar(string numeroOperacion)
        {
            return Buscar(numeroOperacion, out _);
        }

        // Altura: cantidad de niveles. Cuanto más baja, más rápida la búsqueda.
        public int Altura()
        {
            return Altura(raiz);
        }

        private int Altura(NodoArbol? nodo)
        {
            if (nodo == null)
                return 0;

            return 1 + Math.Max(Altura(nodo.Izquierdo), Altura(nodo.Derecho));
        }

        // Recorrido en orden (izquierda, raíz, derecha): devuelve los números ordenados de menor a mayor.
        public List<Operacion> RecorridoEnOrden()
        {
            List<Operacion> resultado = new List<Operacion>();
            List<NodoArbol> nodos = new List<NodoArbol>();
            NodosEnOrden(raiz, nodos);
            foreach (NodoArbol n in nodos)
                resultado.Add(n.Dato);
            return resultado;
        }
    }
}
