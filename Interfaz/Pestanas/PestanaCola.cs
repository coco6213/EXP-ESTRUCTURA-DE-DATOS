using System.Globalization;

namespace PrototipoCajaArequipa
{
    // PESTAÑA 1 – COLA: las transacciones se atienden en orden de llegada.
    // Hay dos filas, como en la tienda observada: la preferencial se atiende primero.
    internal class PestanaCola : UserControl, IPestana
    {
        private readonly GestorOperaciones gestor;
        private readonly Action<string> avisar;

        private readonly TextBox txtNumero = Estilo.CampoTexto();
        private readonly TextBox txtDni = Estilo.CampoTexto();
        private readonly ComboBox cboTipo = Estilo.Lista();
        private readonly ComboBox cboOrigen = Estilo.Lista();
        private readonly ComboBox cboDestino = Estilo.Lista();
        private readonly TextBox txtMonto = Estilo.CampoTexto();
        private readonly CheckBox chkPreferencial = new CheckBox { Text = "Cliente preferencial", Width = 250, Font = Estilo.Normal };
        private readonly NumericUpDown numCantidad = new NumericUpDown { Width = 250, Minimum = 1, Maximum = 2000, Value = 20 };
        private readonly NumericUpDown numRitmo = new NumericUpDown { Width = 250, Minimum = 1, Maximum = 5000, Value = 20 };
        private readonly NumericUpDown numPreferencial = new NumericUpDown { Width = 250, Minimum = 0, Maximum = 100, Value = 10 };
        private readonly Label lblFrente = Estilo.Etiqueta("", Estilo.Negrita, 600);
        private readonly DataGridView tabla;

        public PestanaCola(GestorOperaciones gestor, Action<string> avisar)
        {
            this.gestor = gestor;
            this.avisar = avisar;
            BackColor = Estilo.Fondo;

            tabla = Estilo.Tabla(Estilo.Cola, Estilo.ColumnasOperacion);

            cboTipo.Items.AddRange(new object[] { "Transferencia", "Recarga de saldo", "Pago de servicio" });
            cboTipo.SelectedIndex = 0;
            cboTipo.SelectedIndexChanged += (s, e) => cboDestino.Enabled = cboTipo.SelectedIndex == 0;
            foreach (string a in gestor.AgenciasOperativas()) { cboOrigen.Items.Add(a); cboDestino.Items.Add(a); }
            cboOrigen.SelectedIndex = 0;
            cboDestino.SelectedIndex = 1;
            txtNumero.Text = gestor.NuevoNumeroLibre();

            FlowLayoutPanel lateral = Estilo.PanelLateral();
            lateral.Controls.Add(Estilo.Etiqueta("Nueva transacción", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Etiqueta("ID de la transacción:"));
            lateral.Controls.Add(txtNumero);
            lateral.Controls.Add(Estilo.Etiqueta("DNI del cliente:"));
            lateral.Controls.Add(txtDni);
            lateral.Controls.Add(Estilo.Etiqueta("Tipo:"));
            lateral.Controls.Add(cboTipo);
            lateral.Controls.Add(Estilo.Etiqueta("Agencia de origen:"));
            lateral.Controls.Add(cboOrigen);
            lateral.Controls.Add(Estilo.Etiqueta("Agencia de destino:"));
            lateral.Controls.Add(cboDestino);
            lateral.Controls.Add(Estilo.Etiqueta("Monto (S/):"));
            lateral.Controls.Add(txtMonto);
            lateral.Controls.Add(chkPreferencial);
            lateral.Controls.Add(Estilo.Boton("➕ Agregar a la cola", Estilo.Cola, EncolarManual));

            // Cada botón simula UNA HORA de llegadas a UNA caja (observación de campo):
            // hora normal ~20 clientes por hora; viernes/sábado se formaban filas de 30 a 40;
            // en campañas había más gente (60 por hora es una estimación: triple de lo normal).
            lateral.Controls.Add(Estilo.Etiqueta("Simular 1 hora en una caja", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("Hora normal: 20 clientes", Estilo.Suave(Estilo.Cola, 0.25), (s, e) => Escenario(20, 20)));
            lateral.Controls.Add(Estilo.Boton("Hora pico: 40 clientes", Estilo.Suave(Estilo.Cola, 0.15), (s, e) => Escenario(40, 40)));
            lateral.Controls.Add(Estilo.Boton("Hora de campaña: 60 clientes", Estilo.Cola, (s, e) => Escenario(60, 60)));

            lateral.Controls.Add(Estilo.Etiqueta("Otra cantidad", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Etiqueta("Cantidad de clientes:"));
            lateral.Controls.Add(numCantidad);
            lateral.Controls.Add(Estilo.Etiqueta("Clientes por hora:"));
            lateral.Controls.Add(numRitmo);
            lateral.Controls.Add(Estilo.Etiqueta("% preferenciales:"));
            lateral.Controls.Add(numPreferencial);
            lateral.Controls.Add(Estilo.Boton("👥 Simular", Estilo.Cola, (s, e) => Simular((int)numCantidad.Value, (int)numRitmo.Value)));

            lateral.Controls.Add(Estilo.Etiqueta("Atender", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("▶ Atender al siguiente", Estilo.Exito, AtenderSiguiente));
            lateral.Controls.Add(Estilo.Boton("⏩ Atender a todos", Estilo.Exito, AtenderTodas));

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            lblFrente.Dock = DockStyle.Top;
            lblFrente.Height = 30;
            centro.Controls.Add(tabla);
            centro.Controls.Add(lblFrente);

            Controls.Add(centro);
            Controls.Add(lateral);
            Controls.Add(Estilo.Encabezado("Llegadas  ·  COLA",
                "El primero que llega es el primero en ser atendido. Los preferenciales pasan primero.",
                Estilo.Cola));
        }

        public void Actualizar()
        {
            // El número que se sugiere siempre es el siguiente correlativo libre (001, 002, 003...).
            txtNumero.Text = gestor.NuevoNumeroLibre();

            tabla.SuspendLayout();
            tabla.Rows.Clear();
            int posicion = 1;

            // Orden real de atención: primero TODOS los preferenciales (en su orden de llegada),
            // y después los generales (también en su orden de llegada).
            foreach (Operacion op in gestor.ColaPreferencial.ComoLista())
                AgregarFila(posicion++, op);
            foreach (Operacion op in gestor.Cola.ComoLista())
                AgregarFila(posicion++, op);
            tabla.ResumeLayout();

            Operacion? siguiente = gestor.SiguienteEnAtender();
            lblFrente.Text = siguiente == null
                ? "No hay nadie esperando."
                : $"Esperando: {gestor.EnEspera}   ·   Sigue: {siguiente.NumeroOperacion}";
        }

        // La columna "Cliente" se toma del propio dato de la operación (EsPreferencial),
        // así se ve claramente si cada cliente es preferencial o no.
        private void AgregarFila(int posicion, Operacion op)
        {
            int i = tabla.Rows.Add(Estilo.FilaOperacion(posicion, op));
            Estilo.ColorearPorEstado(tabla.Rows[i], op, Estilo.ColumnaEstado);   // "En cola" en rojo

            if (op.EsPreferencial)
            {
                DataGridViewRow fila = tabla.Rows[i];
                fila.DefaultCellStyle.BackColor = Estilo.CelestePreferencial;   // celeste = prioridad
                fila.DefaultCellStyle.Font = Estilo.Negrita;
            }
        }

        private void EncolarManual(object? sender, EventArgs e)
        {
            string texto = txtMonto.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal monto))
            {
                MessageBox.Show("Escriba un monto válido. Ejemplo: 150.50", "Monto no válido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TipoOperacion tipo = (TipoOperacion)cboTipo.SelectedIndex;
            string origen = (string)cboOrigen.SelectedItem!;
            string? destino = tipo == TipoOperacion.Transferencia ? (string)cboDestino.SelectedItem! : null;

            Operacion op = new Operacion(txtNumero.Text, tipo, origen, destino, monto, DateTime.Now)
            {
                EsPreferencial = chkPreferencial.Checked,
                Dni = txtDni.Text.Trim()
            };
            string? error = gestor.Encolar(op);

            if (error != null)
            {
                MessageBox.Show(error, "No se pudo agregar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Posición en la que quedó: los preferenciales van detrás de los otros preferenciales;
            // los generales, detrás de todos.
            int posicionEnFila = op.EsPreferencial ? gestor.ColaPreferencial.Cantidad : gestor.EnEspera;
            string tipoCliente = op.EsPreferencial ? "★ PREFERENCIAL (pasa primero)" : "GENERAL (en orden de llegada)";

            MessageBox.Show($"Número: {op.NumeroOperacion}" + Environment.NewLine +
                            $"Cliente: {tipoCliente}" + Environment.NewLine +
                            $"Posición en la fila: {posicionEnFila}",
                "✅ Agregada a la cola", MessageBoxButtons.OK, MessageBoxIcon.Information);

            avisar($"{op.NumeroOperacion} agregada como cliente {(op.EsPreferencial ? "preferencial" : "general")}.");
            txtMonto.Clear();
            txtDni.Clear();
            chkPreferencial.Checked = false;   // la casilla vuelve a quedar sin marcar para el siguiente
            Actualizar();
        }

        // Valores tomados de la observación de campo (ver la carpeta "Trabajo de campo").
        private void Escenario(int cantidad, int porHora)
        {
            numCantidad.Value = cantidad;
            numRitmo.Value = porHora;
            Simular(cantidad, porHora);
        }

        private void Simular(int cantidad, int porHora)
        {
            int n = gestor.SimularLlegadas(cantidad, porHora, (int)numPreferencial.Value);
            avisar($"Llegaron {n} clientes a un ritmo de {porHora} por hora (vea la columna Hora).");
            Actualizar();
        }

        private void AtenderSiguiente(object? sender, EventArgs e)
        {
            ResultadoAtencion r = gestor.AtenderSiguiente();

            if (r.Operacion == null)
            {
                MessageBox.Show("No hay nadie esperando.", "Cola vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!r.Registrada)
            {
                MessageBox.Show(r.Mensaje, "Rechazada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string titulo = r.Sincronizada ? "✅ Transacción completada" : "⏳ Completada, envío pendiente";
                MessageBox.Show(r.Operacion.Detalle(), titulo, MessageBoxButtons.OK,
                    r.Sincronizada ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }

            avisar(r.Operacion.NumeroOperacion + ": " + r.Mensaje);
            Actualizar();
        }

        private void AtenderTodas(object? sender, EventArgs e)
        {
            if (gestor.EnEspera == 0)
            {
                MessageBox.Show("No hay nadie esperando.", "Cola vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var (atendidas, sincronizadas, ms) = gestor.AtenderTodas();
            string mensaje = $"Atendidas: {atendidas}" + Environment.NewLine +
                             $"Tiempo: {ms} ms" + Environment.NewLine +
                             $"Enviadas: {sincronizadas}" + Environment.NewLine +
                             $"En reintentos: {atendidas - sincronizadas}";
            MessageBox.Show(mensaje, "✅ Cola atendida", MessageBoxButtons.OK, MessageBoxIcon.Information);
            avisar($"Se atendieron {atendidas} transacciones en {ms} ms.");
            Actualizar();
        }
    }
}
