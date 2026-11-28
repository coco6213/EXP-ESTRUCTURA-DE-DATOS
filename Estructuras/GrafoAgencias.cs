namespace PrototipoCajaArequipa
{
    // Arista de la lista de adyacencia: hacia qué agencia va y cuánto "cuesta" el enlace.
    public class Arista
    {
        public int Destino { get; }
        public int Peso { get; }             // tiempo de enlace en milisegundos (ficticio)
        public Arista? Siguiente { get; set; }

        public Arista(int destino, int peso)
        {
            Destino = destino;
            Peso = peso;
        }
    }

    // Resultado de buscar una ruta mínima.
    public class ResultadoRuta
    {
        public bool Alcanzable { get; set; }
        public List<string> Camino { get; } = new List<string>();
        public int CostoTotal { get; set; }
        public string Motivo { get; set; } = "";

        public string Texto()
        {
            if (!Alcanzable)
                return "Sin ruta: " + Motivo;

            return string.Join(" → ", Camino) + "  (" + CostoTotal + " ms)";
        }
    }

    // GRAFO NO DIRIGIDO Y PONDERADO DE LA RED DE AGENCIAS.
    // Vértices: agencias. Aristas: enlaces de comunicación con su tiempo de respuesta.
    // Cada agencia tiene una lista enlazada con sus vecinos (lista de adyacencia).
    public class GrafoAgencias
    {
        private readonly List<Agencia> agencias = new List<Agencia>();
        private readonly List<Arista?> adyacencia = new List<Arista?>();

        public IReadOnlyList<Agencia> Agencias
        {
            get { return agencias; }
        }

        public int AgregarAgencia(Agencia agencia)
        {
            agencias.Add(agencia);
            adyacencia.Add(null);
            return agencias.Count - 1;
        }

        public int IndiceDe(string nombre)
        {
            for (int i = 0; i < agencias.Count; i++)
            {
                if (agencias[i].Nombre == nombre)
                    return i;
            }

            return -1;
        }

        public Agencia? BuscarAgencia(string nombre)
        {
            int i = IndiceDe(nombre);
            return i >= 0 ? agencias[i] : null;
        }

        // Enlace en ambos sentidos (grafo no dirigido): se agrega una arista en cada lista.
        public void Conectar(string a, string b, int peso)
        {
            int i = IndiceDe(a);
            int j = IndiceDe(b);

            Arista desdeA = new Arista(j, peso);
            desdeA.Siguiente = adyacencia[i];
            adyacencia[i] = desdeA;

            Arista desdeB = new Arista(i, peso);
            desdeB.Siguiente = adyacencia[j];
            adyacencia[j] = desdeB;
        }

        // Devuelve cada enlace una sola vez (para dibujar el grafo).
        public List<(int Origen, int Destino, int Peso)> Enlaces()
        {
            List<(int, int, int)> resultado = new List<(int, int, int)>();

            for (int i = 0; i < adyacencia.Count; i++)
            {
                for (Arista? a = adyacencia[i]; a != null; a = a.Siguiente)
                {
                    if (i < a.Destino)
                        resultado.Add((i, a.Destino, a.Peso));
                }
            }

            return resultado;
        }

        // ALGORITMO DE DIJKSTRA: ruta de menor costo entre dos agencias.
        // Las agencias sin conexión no pueden usarse como paso intermedio ni como destino.
        public ResultadoRuta RutaMinima(string origen, string destino)
        {
            ResultadoRuta resultado = new ResultadoRuta();
            int o = IndiceDe(origen);
            int d = IndiceDe(destino);

            if (o < 0 || d < 0)
            {
                resultado.Motivo = "agencia desconocida";
                return resultado;
            }

            if (!agencias[d].Conectada)
            {
                resultado.Motivo = destino + " no tiene conexión";
                return resultado;
            }

            int n = agencias.Count;
            int[] distancia = new int[n];
            int[] previo = new int[n];
            bool[] visitado = new bool[n];

            for (int i = 0; i < n; i++)
            {
                distancia[i] = int.MaxValue;
                previo[i] = -1;
            }

            distancia[o] = 0;

            for (int paso = 0; paso < n; paso++)
            {
                // 1) Elegir la agencia no visitada con menor distancia conocida.
                int u = -1;
                for (int i = 0; i < n; i++)
                {
                    if (!visitado[i] && agencias[i].Conectada && distancia[i] != int.MaxValue &&
                        (u == -1 || distancia[i] < distancia[u]))
                        u = i;
                }

                if (u == -1 || u == d)
                    break;   // no quedan agencias alcanzables, o ya llegamos al destino

                visitado[u] = true;

                // 2) Revisar sus vecinos: si pasar por u es más corto, actualizar.
                for (Arista? a = adyacencia[u]; a != null; a = a.Siguiente)
                {
                    int v = a.Destino;
                    if (visitado[v] || !agencias[v].Conectada)
                        continue;

                    int nueva = distancia[u] + a.Peso;
                    if (nueva < distancia[v])
                    {
                        distancia[v] = nueva;
                        previo[v] = u;
                    }
                }
            }

            if (distancia[d] == int.MaxValue)
            {
                resultado.Motivo = "no hay un camino con agencias conectadas hasta " + destino;
                return resultado;
            }

            // 3) Reconstruir el camino yendo hacia atrás con "previo".
            for (int v = d; v != -1; v = previo[v])
                resultado.Camino.Insert(0, agencias[v].Nombre);

            resultado.Alcanzable = true;
            resultado.CostoTotal = distancia[d];
            return resultado;
        }
    }
}
