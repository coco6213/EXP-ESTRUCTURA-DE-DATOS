using System.Diagnostics;

namespace PrototipoCajaArequipa
{
    // Resultado de atender una transacción de la cola.
    public class ResultadoAtencion
    {
        public Operacion? Operacion { get; set; }
        public bool Registrada { get; set; }
        public bool Sincronizada { get; set; }
        public string Mensaje { get; set; } = "";
    }

    // Coordina TODAS las estructuras. Atender o revertir una operación cambia varias a la vez;
    // si cada pantalla lo hiciera por su cuenta, sería fácil olvidar un paso y dejar datos
    // incoherentes. Aquí esa coordinación está escrita en un solo lugar.
    public class GestorOperaciones
    {
        public const decimal MontoMinimo = 0.01m;
        public const decimal MontoMaximo = 5000.00m;   // límite ficticio del prototipo

        // Dos filas, como en la tienda observada: la preferencial se atiende primero.
        private readonly ColaTransacciones colaPreferencial = new ColaTransacciones();    // llegada preferencial (FIFO)
        private readonly ColaTransacciones cola = new ColaTransacciones();                // llegada general (FIFO)
        private readonly ListaSimpleOperaciones registro = new ListaSimpleOperaciones();  // operaciones activas
        private readonly ArbolOperaciones arbol = new ArbolOperaciones();                 // consulta por código
        private readonly ListaDobleHistorial historial = new ListaDobleHistorial();       // historial completo
        private readonly Pila<Operacion> reversibles = new Pila<Operacion>();             // revertir último abono
        private readonly ListaCircularPendientes reintentos = new ListaCircularPendientes(); // reintentos de envío
        private readonly GrafoAgencias red = CatalogoAgencias.CrearRed();                 // red de agencias
        private readonly GeneradorTransacciones generador = new GeneradorTransacciones(2026);

        public ColaTransacciones Cola { get { return cola; } }
        public ColaTransacciones ColaPreferencial { get { return colaPreferencial; } }

        public int EnEspera
        {
            get { return cola.Cantidad + colaPreferencial.Cantidad; }
        }

        // Quién se atendería ahora: primero la fila preferencial; si está vacía, la general.
        public Operacion? SiguienteEnAtender()
        {
            return colaPreferencial.VerFrente() ?? cola.VerFrente();
        }
        public ListaSimpleOperaciones Registro { get { return registro; } }
        public ArbolOperaciones Arbol { get { return arbol; } }
        public ListaDobleHistorial Historial { get { return historial; } }
        public Pila<Operacion> Reversibles { get { return reversibles; } }
        public ListaCircularPendientes Reintentos { get { return reintentos; } }
        public GrafoAgencias Red { get { return red; } }

        // Agencias donde se pueden hacer operaciones (todas menos la sede central).
        public List<string> AgenciasOperativas()
        {
            List<string> nombres = new List<string>();
            foreach (Agencia a in red.Agencias)
            {
                if (!a.EsSede)
                    nombres.Add(a.Nombre);
            }
            return nombres;
        }

        // ===================== Validaciones =====================

        public string? ValidarNumero(string numeroOperacion)
        {
            string numero = numeroOperacion.Trim().ToUpper();

            if (numero == "")
                return "El ID no puede estar vacío.";

            if (numero.Contains(' '))
                return "El ID no puede tener espacios.";

            // Se busca en el árbol (todas las registradas) y en la cola (las que aún esperan).
            if (arbol.Buscar(numero) != null || cola.Contiene(numero) || colaPreferencial.Contiene(numero))
                return $"Ya existe una transacción con el ID {numero}.";

            return null;
        }

        // DNI ficticio: solo números, de 5 a 8 cifras.
        public string? ValidarDni(string dni)
        {
            string limpio = dni.Trim();
            if (limpio.Length < 5 || limpio.Length > 8 || !limpio.All(char.IsDigit))
                return "El DNI debe tener solo números (de 5 a 8 cifras).";
            return null;
        }

        public string? ValidarMonto(decimal monto)
        {
            if (monto < MontoMinimo || monto > MontoMaximo)
                return "El monto debe estar entre S/ 0.01 y S/ 5,000.00.";

            if (decimal.Round(monto, 2) != monto)
                return "El monto puede tener como máximo 2 decimales.";

            return null;
        }

        // Números de operación correlativos: 001, 002, 003... Se salta los que ya estén en uso.
        private int siguienteSerie = 1;

        public string NuevoNumeroLibre()
        {
            while (ValidarNumero(siguienteSerie.ToString("D3")) != null)
                siguienteSerie++;
            return siguienteSerie.ToString("D3");
        }

        // DNI ficticios en el orden pedido por el grupo:
        // 11111, 22222, ..., 99999 y luego 11112, 11113, 11114...
        private int contadorDni = 0;

        public string SiguienteDni()
        {
            string dni = contadorDni < 9
                ? new string((char)('1' + contadorDni), 5)
                : (11111 + (contadorDni - 8)).ToString();
            contadorDni++;
            return dni;
        }

        // ===================== 1) COLA: llegada =====================

        // Devuelve un mensaje de error, o null si la transacción entró a la cola.
        public string? Encolar(Operacion operacion)
        {
            string? error = ValidarNumero(operacion.NumeroOperacion) ?? ValidarDni(operacion.Dni) ?? ValidarMonto(operacion.Monto);
            if (error != null)
                return error;

            if (operacion.Tipo == TipoOperacion.Transferencia &&
                (operacion.AgenciaDestino == null || operacion.AgenciaDestino == operacion.AgenciaOrigen))
                return "La agencia que recibe debe ser distinta a la agencia donde se realizó.";

            // Desde que llega, la operación entra al árbol: así se puede buscar aunque aún esté en cola.
            // El árbol rechaza números repetidos (segunda barrera contra duplicados).
            if (!arbol.Insertar(operacion))
                return $"Ya existe una operación con el ID {operacion.NumeroOperacion}.";

            if (operacion.EsPreferencial)
                colaPreferencial.Encolar(operacion);
            else
                cola.Encolar(operacion);
            return null;
        }

        // Simula la llegada de "cantidad" clientes a un ritmo de "llegadasPorHora".
        // "porcentajePreferencial" indica qué parte de los clientes va a la fila preferencial.
        public int SimularLlegadas(int cantidad, int llegadasPorHora, int porcentajePreferencial)
        {
            List<string> agencias = AgenciasOperativas();
            DateTime inicio = DateTime.Now;
            double segundosEntreLlegadas = 3600.0 / Math.Max(1, llegadasPorHora);

            for (int i = 0; i < cantidad; i++)
            {
                DateTime llegada = inicio.AddSeconds(i * segundosEntreLlegadas);
                Operacion op = generador.Nueva(NuevoNumeroLibre(), agencias, llegada);
                op.EsPreferencial = generador.Sorteo(porcentajePreferencial);
                op.Dni = SiguienteDni();
                arbol.Insertar(op);   // se puede buscar desde que llega

                if (op.EsPreferencial)
                    colaPreferencial.Encolar(op);
                else
                    cola.Encolar(op);
            }

            return cantidad;
        }

        // ===================== 2) Atender (desencolar y registrar) =====================

        public ResultadoAtencion AtenderSiguiente()
        {
            ResultadoAtencion resultado = new ResultadoAtencion();

            // Prioridad observada en la tienda: primero la fila preferencial, luego la general.
            Operacion? operacion = colaPreferencial.EstaVacia() ? cola.Desencolar() : colaPreferencial.Desencolar();

            if (operacion == null)
            {
                resultado.Mensaje = "No hay transacciones en la cola.";
                return resultado;
            }

            resultado.Operacion = operacion;
            // (La operación ya está en el árbol desde que llegó a la cola.)

            registro.AgregarOperacion(operacion);   // lista simple: activas
            historial.AgregarFinal(operacion);      // lista doble: historial
            if (operacion.EsReversible)
                reversibles.Push(operacion);        // pila: se podrá revertir

            resultado.Registrada = true;
            resultado.Sincronizada = IntentarSincronizar(operacion);
            resultado.Mensaje = resultado.Sincronizada
                ? "Completada y enviada."
                : "Completada. Agencia sin conexión: se reintentará.";
            return resultado;
        }

        // Atiende toda la cola y mide cuánto tardó (para comprobar que no colapsa en un pico).
        public (int Atendidas, int Sincronizadas, long Milisegundos) AtenderTodas()
        {
            int atendidas = 0, sincronizadas = 0;
            Stopwatch reloj = Stopwatch.StartNew();

            while (!cola.EstaVacia() || !colaPreferencial.EstaVacia())
            {
                ResultadoAtencion r = AtenderSiguiente();
                if (r.Registrada) atendidas++;
                if (r.Sincronizada) sincronizadas++;
            }

            reloj.Stop();
            return (atendidas, sincronizadas, reloj.ElapsedMilliseconds);
        }

        // ===================== 3) GRAFO: sincronización =====================

        // Busca la ruta mínima desde la sede hasta la agencia. Si no hay ruta, va a reintentos.
        private bool IntentarSincronizar(Operacion operacion)
        {
            ResultadoRuta ruta = red.RutaMinima(CatalogoAgencias.Sede, operacion.AgenciaSincronizacion);

            if (ruta.Alcanzable)
            {
                operacion.Estado = EstadoOperacion.Enviada;
                operacion.RutaSincronizacion = ruta.Texto();
                return true;
            }

            operacion.Estado = EstadoOperacion.PendienteEnvio;
            operacion.RutaSincronizacion = "";
            if (reintentos.Buscar(operacion.NumeroOperacion) == null)
                reintentos.Agregar(operacion);
            return false;
        }

        public void CambiarConexion(string agencia)
        {
            Agencia? a = red.BuscarAgencia(agencia);
            if (a != null && !a.EsSede)
                a.Conectada = !a.Conectada;
        }

        // ===================== 4) LISTA CIRCULAR: reintentos =====================

        // Revisa cada pendiente UNA vez. Se cuenta antes de empezar y se dan exactamente esos pasos:
        // así la ronda termina aunque se eliminen nodos durante el recorrido (no hay bucle infinito).
        public List<string> RondaDeReintentos()
        {
            List<string> pasos = new List<string>();
            int total = reintentos.Contar();
            int enviadas = 0;

            for (int paso = 1; paso <= total; paso++)
            {
                Operacion? operacion = reintentos.ObtenerActual();
                if (operacion == null)
                    break;

                ResultadoRuta ruta = red.RutaMinima(CatalogoAgencias.Sede, operacion.AgenciaSincronizacion);
                string inicio = $"Paso {paso} de {total}: {operacion.NumeroOperacion} → {operacion.AgenciaSincronizacion}";

                if (ruta.Alcanzable)
                {
                    operacion.Estado = EstadoOperacion.Enviada;
                    operacion.RutaSincronizacion = ruta.Texto();
                    reintentos.Eliminar(operacion.NumeroOperacion);   // el cursor pasa solo a la siguiente
                    enviadas++;
                    pasos.Add(inicio + "  ✔ ENVIADA: " + ruta.Texto());
                }
                else
                {
                    reintentos.Avanzar();   // se queda para la próxima ronda
                    pasos.Add(inicio + "  ✖ sigue pendiente");
                }
            }

            if (total > 0)
                pasos.Add($"Fin de la ronda: revisadas {total} · enviadas {enviadas} · pendientes {total - enviadas}");

            return pasos;
        }

        // ===================== 5) PILA: revertir último abono errado =====================

        public Operacion? ProximaReversible()
        {
            return reversibles.IsEmpty() ? null : reversibles.Top();
        }

        // Saca la cima de la pila y deja coherentes las demás estructuras.
        // (Simulación: no mueve dinero real.)
        public Operacion? RevertirUltima()
        {
            if (reversibles.IsEmpty())   // se revisa antes porque Pop() con la pila vacía lanza una excepción
                return null;

            Operacion operacion = reversibles.Pop();
            AplicarReversion(operacion);
            return operacion;
        }

        // Revertir una operación ELEGIDA por su ID (como hacía el supervisor con la serie de la boleta).
        // 1) El árbol la encuentra rápido por su ID.
        // 2) En la pila se sacan las de ENCIMA a una pila auxiliar, se quita la buscada y las demás
        //    se devuelven en el mismo orden. Así se respeta la pila: solo se usan Push y Pop.
        // Devuelve null y explica el motivo si no se puede revertir.
        public Operacion? RevertirPorId(string id, out string motivo, out int movidasAuxiliar)
        {
            motivo = "";
            movidasAuxiliar = 0;
            Operacion? buscada = arbol.Buscar(id);

            if (buscada == null) { motivo = $"No existe la transacción {id.Trim().ToUpper()}."; return null; }
            if (buscada.Estado == EstadoOperacion.Revertida) { motivo = "Esa transacción ya fue revertida."; return null; }
            if (buscada.Estado == EstadoOperacion.EnCola) { motivo = "Esa transacción aún está en cola: primero debe atenderse."; return null; }
            if (!buscada.EsReversible) { motivo = "Los pagos de servicio no se pueden revertir."; return null; }

            Pila<Operacion> auxiliar = new Pila<Operacion>();
            Operacion? encontrada = null;

            while (!reversibles.IsEmpty())
            {
                Operacion arriba = reversibles.Pop();
                if (arriba == buscada) { encontrada = arriba; break; }
                auxiliar.Push(arriba);
                movidasAuxiliar++;
            }

            while (!auxiliar.IsEmpty())       // devolver las demás en el mismo orden
                reversibles.Push(auxiliar.Pop());

            if (encontrada == null)
            {
                motivo = "Ya se cerró el día de esa transacción: no se puede revertir.";
                return null;
            }

            AplicarReversion(encontrada);
            return encontrada;
        }

        // Deja coherentes las demás estructuras después de revertir. (Simulación: no mueve dinero real.)
        private void AplicarReversion(Operacion operacion)
        {
            operacion.Estado = EstadoOperacion.Revertida;            // el historial y el árbol ven este cambio
            registro.EliminarOperacion(operacion.NumeroOperacion);    // ya no es una operación activa
            reintentos.Eliminar(operacion.NumeroOperacion);           // si estaba pendiente, ya no se envía
        }

        public void CerrarDia()
        {
            reversibles.Clear();
        }

        // ===================== 6) ÁRBOL vs. búsqueda lineal =====================

        public Operacion? ConsultarEnArbol(string numero, out int comparaciones)
        {
            return arbol.Buscar(numero, out comparaciones);
        }

        // Búsqueda lineal: revisa una por una todas las operaciones conocidas
        // (historial y luego las que esperan en las colas) y cuenta los pasos.
        public Operacion? ConsultarLineal(string numero, out int comparaciones)
        {
            Operacion? encontrada = historial.BuscarPorNumero(numero, out comparaciones);
            if (encontrada != null)
                return encontrada;

            string buscado = numero.Trim().ToUpper();
            foreach (ColaTransacciones c in new[] { colaPreferencial, cola })
            {
                foreach (Operacion op in c.ComoLista())
                {
                    comparaciones++;
                    if (op.NumeroOperacion == buscado)
                        return op;
                }
            }

            return null;
        }

        // Búsqueda POR DNI (cuando el cliente perdió su boleta y no sabe el ID).
        // El árbol está ordenado por ID, no por DNI; por eso aquí se recorre el historial
        // (lista doble) de principio a fin y luego las colas, y se filtra.
        // La fecha y la hora son OPCIONALES (null = no filtrar). La hora tiene una tolerancia
        // de ±1 hora porque el cliente la recuerda "más o menos".
        public List<Operacion> BuscarPorDni(string dni, DateTime? fecha, int? horaAproximada)
        {
            string buscado = dni.Trim();
            List<Operacion> resultado = new List<Operacion>();

            List<Operacion> todas = historial.ComoListaAdelante();
            todas.AddRange(colaPreferencial.ComoLista());   // también las que aún esperan en cola
            todas.AddRange(cola.ComoLista());

            foreach (Operacion op in todas)
            {
                if (op.Dni != buscado)
                    continue;
                if (fecha.HasValue && op.FechaHoraLlegada.Date != fecha.Value.Date)
                    continue;
                if (horaAproximada.HasValue && Math.Abs(op.FechaHoraLlegada.Hour - horaAproximada.Value) > 1)
                    continue;

                resultado.Add(op);
            }

            return resultado;
        }

        // Por qué no se pudo enviar una operación (para la pestaña de reintentos).
        public string MotivoPendiente(Operacion operacion)
        {
            ResultadoRuta ruta = red.RutaMinima(CatalogoAgencias.Sede, operacion.AgenciaSincronizacion);
            if (ruta.Alcanzable)
                return "Ya hay conexión: reintente";

            Agencia? destino = red.BuscarAgencia(operacion.AgenciaSincronizacion);
            return destino != null && !destino.Conectada
                ? "Sin conexión con " + operacion.AgenciaSincronizacion
                : "Sin camino: hay agencias intermedias sin conexión";
        }

        public List<string> NombresSinConexion()
        {
            List<string> nombres = new List<string>();
            foreach (Agencia a in red.Agencias)
            {
                if (!a.Conectada) nombres.Add(a.Nombre);
            }
            return nombres;
        }

        public int AgenciasSinConexion()
        {
            int total = 0;
            foreach (Agencia a in red.Agencias)
            {
                if (!a.Conectada) total++;
            }
            return total;
        }
    }
}
