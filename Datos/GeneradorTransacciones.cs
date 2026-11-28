namespace PrototipoCajaArequipa
{
    // Crea transacciones FICTICIAS para simular la llegada de clientes (por ejemplo, un pico de fin de mes).
    // No se conecta a ningún banco: los datos se inventan al azar dentro de rangos razonables.
    public class GeneradorTransacciones
    {
        private readonly Random azar;

        public GeneradorTransacciones(int semilla)
        {
            azar = new Random(semilla);
        }

        // Número de operación de 8 dígitos, como el que aparece en un voucher de billetera.
        // Al ser aleatorio (no correlativo), el árbol de búsqueda queda más equilibrado.
        public string NuevoNumero()
        {
            return azar.Next(10000000, 100000000).ToString();
        }

        // Devuelve true con la probabilidad indicada (por ejemplo, 10 = 10 %).
        public bool Sorteo(int porcentaje)
        {
            return azar.Next(100) < porcentaje;
        }

        public Operacion Nueva(string numero, IReadOnlyList<string> agencias, DateTime llegada)
        {
            // Proporciones aproximadas: 50 % transferencias, 30 % recargas, 20 % pagos de servicio.
            int dado = azar.Next(100);
            TipoOperacion tipo = dado < 50 ? TipoOperacion.Transferencia
                               : dado < 80 ? TipoOperacion.Recarga
                               : TipoOperacion.PagoServicio;

            string origen = agencias[azar.Next(agencias.Count)];
            string? destino = null;

            if (tipo == TipoOperacion.Transferencia)
            {
                do { destino = agencias[azar.Next(agencias.Count)]; } while (destino == origen);
            }

            // Montos entre S/ 5.00 y S/ 1,500.00 con dos decimales.
            decimal monto = azar.Next(500, 150001) / 100m;

            return new Operacion(numero, tipo, origen, destino, monto, llegada);
        }
    }
}
