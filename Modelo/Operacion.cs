using System.Globalization;

namespace PrototipoCajaArequipa
{
    // Tipos de operación de la billetera. Un "enum" es una lista cerrada de valores.
    public enum TipoOperacion
    {
        Transferencia,
        Recarga,
        PagoServicio
    }

    // Ciclo de vida de una operación:
    // EnCola -> (se atiende) -> Enviada, o PendienteEnvio si la agencia no tiene conexión.
    // Cualquier operación reversible puede terminar como Revertida.
    public enum EstadoOperacion
    {
        EnCola,
        PendienteEnvio,
        Enviada,
        Revertida
    }

    // Dato central del prototipo.
    // Por cada operación se crea UN solo objeto; los nodos de todas las estructuras
    // guardan una referencia a ese mismo objeto (no copias).
    public class Operacion
    {
        public string NumeroOperacion { get; }
        public TipoOperacion Tipo { get; }
        public string AgenciaOrigen { get; }
        public string? AgenciaDestino { get; }        // solo en transferencias
        public decimal Monto { get; }                  // decimal evita errores de redondeo con dinero
        public DateTime FechaHoraLlegada { get; }      // momento en que entró a la cola
        public EstadoOperacion Estado { get; set; }
        public string RutaSincronizacion { get; set; } = "";
        public bool EsPreferencial { get; set; }       // cliente preferencial (fila con prioridad)
        public string Dni { get; set; } = "";          // DNI ficticio del cliente

        public Operacion(string numeroOperacion, TipoOperacion tipo, string agenciaOrigen,
                         string? agenciaDestino, decimal monto, DateTime fechaHoraLlegada)
        {
            NumeroOperacion = numeroOperacion.Trim().ToUpper();
            Tipo = tipo;
            AgenciaOrigen = agenciaOrigen;
            AgenciaDestino = agenciaDestino;
            Monto = monto;
            FechaHoraLlegada = fechaHoraLlegada;
            Estado = EstadoOperacion.EnCola;
        }

        // Regla del prototipo: los pagos de servicio no se pueden revertir.
        public bool EsReversible
        {
            get { return Tipo != TipoOperacion.PagoServicio; }
        }

        // Agencia con la que hay que sincronizar: la que recibe el abono en una transferencia,
        // o la agencia donde se hizo la operación en los demás casos.
        public string AgenciaSincronizacion
        {
            get { return AgenciaDestino ?? AgenciaOrigen; }
        }

        public string NombreTipo()
        {
            switch (Tipo)
            {
                case TipoOperacion.Transferencia: return "Transferencia";
                case TipoOperacion.Recarga: return "Recarga de saldo";
                default: return "Pago de servicio";
            }
        }

        public string NombreEstado()
        {
            switch (Estado)
            {
                case EstadoOperacion.EnCola: return "En cola";
                case EstadoOperacion.PendienteEnvio: return "Pendiente de envío";
                case EstadoOperacion.Enviada: return "Enviada";
                default: return "REVERTIDA";
            }
        }

        public string MontoTexto()
        {
            return "S/ " + Monto.ToString("#,##0.00", CultureInfo.InvariantCulture);
        }

        public string AgenciasTexto()
        {
            if (AgenciaDestino == null)
                return AgenciaOrigen;

            return AgenciaOrigen + " → " + AgenciaDestino;
        }

        public string HoraTexto()
        {
            return FechaHoraLlegada.ToString("HH:mm:ss");
        }

        public string Detalle()
        {
            string texto =
                "ID de la transacción: " + NumeroOperacion + Environment.NewLine +
                "DNI del cliente: " + (Dni == "" ? "-" : Dni) + Environment.NewLine +
                "Tipo: " + NombreTipo() + Environment.NewLine +
                "Cliente: " + (EsPreferencial ? "Preferencial" : "General") + Environment.NewLine +
                "Agencia donde se realizó: " + AgenciaOrigen + Environment.NewLine;

            if (AgenciaDestino != null)
                texto += "Agencia que recibe: " + AgenciaDestino + Environment.NewLine;

            texto +=
                "Monto: " + MontoTexto() + Environment.NewLine +
                "Llegada: " + FechaHoraLlegada.ToString("dd/MM/yyyy HH:mm:ss") + Environment.NewLine +
                "Estado: " + NombreEstado();

            if (RutaSincronizacion != "")
                texto += Environment.NewLine + "Ruta de sincronización: " + RutaSincronizacion;

            return texto;
        }

        // La pila usa ToString() para mostrar su contenido.
        public override string ToString()
        {
            return NumeroOperacion;
        }
    }
}
