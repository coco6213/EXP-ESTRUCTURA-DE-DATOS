namespace PrototipoCajaArequipa
{
    // Agencia ficticia: es un vértice (nodo) del grafo de la red de agencias.
    // "Conectada" simula la conectividad intermitente de las zonas rurales.
    public class Agencia
    {
        public string Nombre { get; }
        public bool Conectada { get; set; }
        public bool EsSede { get; }

        // Posición para dibujar el grafo en la pantalla.
        public int X { get; }
        public int Y { get; }

        public Agencia(string nombre, bool conectada, int x, int y, bool esSede = false)
        {
            Nombre = nombre;
            Conectada = conectada;
            X = x;
            Y = y;
            EsSede = esSede;
        }

        public string EstadoTexto()
        {
            return Conectada ? "conectada" : "SIN CONEXIÓN";
        }
    }
}
