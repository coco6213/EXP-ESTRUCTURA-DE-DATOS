namespace PrototipoCajaArequipa
{
    // Nodo de la cola: guarda la operación y una referencia al siguiente en la fila.
    public class NodoCola
    {
        public Operacion Dato { get; }
        public NodoCola? Siguiente { get; set; }

        public NodoCola(Operacion dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    // COLA DE LLEGADA DE TRANSACCIONES (FIFO: el primero que llega es el primero que se atiende).
    // Implementada con nodos enlazados: "frente" es quien se atiende y "final" donde se forma
    // el siguiente que llega. Encolar y desencolar toman un solo paso, sin mover a nadie.
    public class ColaTransacciones
    {
        private NodoCola? frente;
        private NodoCola? final;
        private int cantidad;

        public int Cantidad
        {
            get { return cantidad; }
        }

        public bool EstaVacia()
        {
            return frente == null;
        }

        // La transacción que llega se forma al final de la fila.
        public void Encolar(Operacion operacion)
        {
            NodoCola nuevo = new NodoCola(operacion);

            if (final == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.Siguiente = nuevo;
                final = nuevo;
            }

            cantidad++;
        }

        // Se atiende a quien está al frente. Devuelve null si la cola está vacía.
        public Operacion? Desencolar()
        {
            if (frente == null)
                return null;

            Operacion operacion = frente.Dato;
            frente = frente.Siguiente;

            if (frente == null)
                final = null;   // la cola quedó vacía

            cantidad--;
            return operacion;
        }

        // Consulta quién sigue, sin sacarlo de la fila.
        public Operacion? VerFrente()
        {
            return frente?.Dato;
        }

        public bool Contiene(string numeroOperacion)
        {
            string numero = numeroOperacion.Trim().ToUpper();
            NodoCola? actual = frente;

            while (actual != null)
            {
                if (actual.Dato.NumeroOperacion == numero)
                    return true;

                actual = actual.Siguiente;
            }

            return false;
        }

        // Copia el contenido en orden de llegada, solo para mostrarlo en pantalla.
        public List<Operacion> ComoLista()
        {
            List<Operacion> resultado = new List<Operacion>();
            NodoCola? actual = frente;

            while (actual != null)
            {
                resultado.Add(actual.Dato);
                actual = actual.Siguiente;
            }

            return resultado;
        }
    }
}
