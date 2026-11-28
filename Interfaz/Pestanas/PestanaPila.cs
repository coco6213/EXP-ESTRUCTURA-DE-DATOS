namespace PrototipoCajaArequipa
{
    // PESTAÑA 4 – PILA: revertir abonos errados del día.
    // • "Revertir la de arriba": saca la de ARRIBA de la pila (LIFO puro).
    // • "Revertir por ID": como hacía el supervisor con la serie de la boleta; las de encima pasan a
    //   una pila auxiliar, se quita la elegida y las demás vuelven en el mismo orden.
    // • "Buscar por DNI": si el cliente perdió la boleta (fecha y hora son opcionales).
    internal class PestanaPila : UserControl, IPestana
    {
        private const int ColumnaEstado = 8;

        private readonly GestorOperaciones gestor;
        private readonly Action<string> avisar;
        private readonly TextBox txtId = Estilo.CampoTexto();
        private readonly DataGridView tabla = Estilo.Tabla(Estilo.Pila,
            ("Posición", 95), ("ID", 60), ("DNI", 70), ("Tipo", 125), ("Origen", 105), ("Destino", 105),
            ("Monto", 95), ("Hora", 75), ("Estado", 0));
        private readonly Label lblCima = new Label { Dock = DockStyle.Fill, Font = Estilo.Negrita, ForeColor = Estilo.Texto, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Label lblFecha = new Label
        {
            Dock = DockStyle.Right, Width = 260, Font = Estilo.Negrita, ForeColor = Color.FromArgb(20, 110, 60),
            TextAlign = ContentAlignment.MiddleRight
        };

        // Búsqueda por DNI: la fecha y la hora son opcionales (casillas desmarcadas = no se filtra).
        private readonly TextBox txtDni = Estilo.CampoTexto();
        private readonly CheckBox chkFecha = new CheckBox { Text = "Filtrar por fecha:", Width = 250, Font = Estilo.Normal };
        private readonly DateTimePicker dtpFecha = new DateTimePicker { Width = 250, Format = DateTimePickerFormat.Short, Font = Estilo.Normal, Enabled = false };
        private readonly CheckBox chkHora = new CheckBox { Text = "Hora aproximada (±1 hora):", Width = 250, Font = Estilo.Normal };
        private readonly NumericUpDown numHora = new NumericUpDown { Width = 250, Minimum = 0, Maximum = 23, Enabled = false };

        private List<Operacion>? resultados;   // null = se muestra la pila; con datos = resultados de una búsqueda
        private string tituloResultados = "";

        public PestanaPila(GestorOperaciones gestor, Action<string> avisar)
        {
            this.gestor = gestor;
            this.avisar = avisar;
            BackColor = Estilo.Fondo;

            numHora.Value = DateTime.Now.Hour;
            chkFecha.CheckedChanged += (s, e) => dtpFecha.Enabled = chkFecha.Checked;
            chkHora.CheckedChanged += (s, e) => numHora.Enabled = chkHora.Checked;

            // Al hacer clic en una fila, su ID se copia al cuadro de texto.
            tabla.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    txtId.Text = tabla.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
            };

            FlowLayoutPanel lateral = Estilo.PanelLateral();

            lateral.Controls.Add(Estilo.Etiqueta("Por ID", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Etiqueta("ID (o clic en la tabla):"));
            lateral.Controls.Add(txtId);
            lateral.Controls.Add(Estilo.Boton("🔎 Buscar", Estilo.Suave(Estilo.Pila, 0.15), BuscarPorId));
            lateral.Controls.Add(Estilo.Boton("↩ Revertir esta transacción", Estilo.Pila, RevertirPorId));

            lateral.Controls.Add(Estilo.Etiqueta("¿Perdió la boleta? Por DNI", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Etiqueta("DNI del cliente:"));
            lateral.Controls.Add(txtDni);
            lateral.Controls.Add(chkFecha);
            lateral.Controls.Add(dtpFecha);
            lateral.Controls.Add(chkHora);
            lateral.Controls.Add(numHora);
            lateral.Controls.Add(Estilo.Boton("🔎 Buscar por DNI", Estilo.Suave(Estilo.Pila, 0.15), BuscarPorDni));
            lateral.Controls.Add(Estilo.Boton("📋 Ver la pila completa", Estilo.Suave(Estilo.Pila, 0.3), (s, e) => { resultados = null; Actualizar(); }));

            lateral.Controls.Add(Estilo.Etiqueta("La última de la pila", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("👁 Ver la de arriba", Estilo.Suave(Estilo.Pila, 0.3), VerCima));
            lateral.Controls.Add(Estilo.Boton("↩ Revertir la de arriba", Estilo.Suave(Estilo.Pila, 0.3), RevertirUltima));
            lateral.Controls.Add(Estilo.Etiqueta("Pagos de servicio: no se revierten."));

            lateral.Controls.Add(Estilo.Etiqueta("Fin del día", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("🔒 Cerrar el día", Estilo.Resumen, CerrarDia));

            // Barra sobre la tabla: mensaje a la izquierda y la fecha del día a la derecha.
            Panel barra = new Panel { Dock = DockStyle.Top, Height = 32 };
            barra.Controls.Add(lblCima);
            barra.Controls.Add(lblFecha);

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            centro.Controls.Add(tabla);
            centro.Controls.Add(barra);

            Controls.Add(centro);
            Controls.Add(lateral);
            Controls.Add(Estilo.Encabezado("Revertir  ·  PILA",
                "Deshace un abono errado del día. Búsquelo por su ID o, si perdió la boleta, por DNI.",
                Estilo.Pila));
        }

        public void Actualizar()
        {
            lblFecha.Text = "📅 Fecha: " + DateTime.Today.ToString("dd/MM/yyyy");
            tabla.Rows.Clear();

            // Modo búsqueda: la tabla muestra los resultados en lugar de la pila.
            if (resultados != null)
            {
                for (int i = 0; i < resultados.Count; i++)
                    AgregarFila("Resultado " + (i + 1), resultados[i]);

                lblCima.Text = resultados.Count == 0
                    ? "🔎 No se encontró ninguna transacción con esos datos."
                    : $"🔎 {tituloResultados}: {resultados.Count}. Haga clic en la correcta y presione \"Revertir esta transacción\".";
                return;
            }

            Operacion[] elementos = gestor.Reversibles.ElementosDesdeTope();
            for (int i = 0; i < elementos.Length; i++)
                AgregarFila(i == 0 ? "ARRIBA ▲" : (i + 1).ToString(), elementos[i]);

            lblCima.Text = elementos.Length == 0
                ? "No hay nada que revertir."
                : $"Se pueden revertir hoy: {elementos.Length}   ·   La de ARRIBA es la última que entró";
        }

        private void AgregarFila(string posicion, Operacion op)
        {
            int fila = tabla.Rows.Add(posicion, op.NumeroOperacion, op.Dni, op.NombreTipo(), op.AgenciaOrigen,
                op.AgenciaDestino ?? "—", op.MontoTexto(), op.HoraTexto(), op.NombreEstado());
            Estilo.ColorearPorEstado(tabla.Rows[fila], op, ColumnaEstado);   // pendiente en rojo, como en el historial
        }

        private void BuscarPorId(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (id == "")
            {
                MessageBox.Show("Escriba un ID.", "Falta el ID", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Operacion? op = gestor.ConsultarEnArbol(id, out _);
            resultados = op == null ? new List<Operacion>() : new List<Operacion> { op };
            tituloResultados = "Búsqueda por ID";
            Actualizar();
        }

        private void BuscarPorDni(object? sender, EventArgs e)
        {
            string? error = gestor.ValidarDni(txtDni.Text);
            if (error != null)
            {
                MessageBox.Show(error, "Revise el DNI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime? fecha = chkFecha.Checked ? dtpFecha.Value : null;
            int? hora = chkHora.Checked ? (int)numHora.Value : null;
            resultados = gestor.BuscarPorDni(txtDni.Text, fecha, hora);
            tituloResultados = $"Transacciones del DNI {txtDni.Text.Trim()}";
            txtId.Clear();
            avisar($"Búsqueda por DNI {txtDni.Text.Trim()}: {resultados.Count} resultado(s).");
            Actualizar();
        }

        private void RevertirPorId(object? sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (id == "")
            {
                MessageBox.Show("Escriba un ID o haga clic en una fila de la tabla.", "Falta el ID", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Operacion? op = gestor.ConsultarEnArbol(id, out _);
            if (op == null)
            {
                MessageBox.Show($"No existe la transacción {id.ToUpper()}.", "No encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Antes de llamar al supervisor, se revisa si de verdad se puede revertir.
            string? impedimento = op.Estado == EstadoOperacion.Revertida ? "Esa transacción ya fue revertida."
                                : op.Estado == EstadoOperacion.EnCola ? "Esa transacción aún está en cola: primero debe atenderse."
                                : !op.EsReversible ? "Los pagos de servicio no se pueden revertir."
                                : null;
            if (impedimento != null)
            {
                MessageBox.Show(impedimento, "No se puede revertir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!PedirAutorizacion(op))
                return;

            Operacion? revertida = gestor.RevertirPorId(id, out string motivo, out int movidas);
            if (revertida == null)
            {
                MessageBox.Show(motivo, "No se puede revertir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"La transacción {revertida.NumeroOperacion} fue revertida." + Environment.NewLine +
                            $"(Se movieron {movidas} transacciones a una pila auxiliar y volvieron a su lugar.)",
                "✅ Revertida", MessageBoxButtons.OK, MessageBoxIcon.Information);
            avisar($"{revertida.NumeroOperacion} revertida por ID.");
            txtId.Clear();
            Actualizar();
        }

        private void VerCima(object? sender, EventArgs e)
        {
            Operacion? cima = gestor.ProximaReversible();
            if (cima == null) { MostrarVacia(); return; }

            MessageBox.Show(cima.Detalle(), "La de arriba", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RevertirUltima(object? sender, EventArgs e)
        {
            Operacion? cima = gestor.ProximaReversible();
            if (cima == null) { MostrarVacia(); return; }

            if (!PedirAutorizacion(cima))
                return;

            Operacion? revertida = gestor.RevertirUltima();
            if (revertida != null)
            {
                MessageBox.Show($"La transacción {revertida.NumeroOperacion} fue revertida.",
                    "✅ Revertida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                avisar($"{revertida.NumeroOperacion} revertida.");
            }
            Actualizar();
        }

        // Como en la tienda observada, la reversión la autoriza un supervisor.
        private bool PedirAutorizacion(Operacion op)
        {
            DialogResult respuesta = MessageBox.Show(op.Detalle() + Environment.NewLine + Environment.NewLine +
                "¿El supervisor autoriza revertirla?",
                "Autorización del supervisor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                avisar("No se revirtió nada.");
                return false;
            }
            return true;
        }

        private void CerrarDia(object? sender, EventArgs e)
        {
            if (gestor.Reversibles.IsEmpty()) { MostrarVacia(); return; }

            DialogResult respuesta = MessageBox.Show($"Las {gestor.Reversibles.Cantidad} transacciones de hoy ya no se podrán revertir. ¿Cerrar el día?",
                "Cerrar el día", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                gestor.CerrarDia();
                avisar("Día cerrado.");
                resultados = null;
                Actualizar();
            }
        }

        private static void MostrarVacia()
        {
            MessageBox.Show("No hay nada que revertir.", "Pila vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
