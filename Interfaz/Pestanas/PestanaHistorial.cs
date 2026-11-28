namespace PrototipoCajaArequipa
{
    // PESTAÑA 3 – LISTA DOBLE: historial que se recorre hacia adelante y hacia atrás.
    internal class PestanaHistorial : UserControl, IPestana
    {
        private readonly GestorOperaciones gestor;
        private readonly DataGridView tabla = Estilo.Tabla(Estilo.Historial, Estilo.ColumnasOperacion);
        private readonly Label lblSentido = Estilo.Etiqueta("", Estilo.Negrita, 900);
        private readonly Label lblPosicion = Estilo.Etiqueta("", Estilo.Negrita);
        private readonly TextBox txtActual = new TextBox
        {
            Multiline = true, ReadOnly = true, Width = 255, Height = 230, Font = Estilo.Normal, BackColor = Color.White,
            ScrollBars = ScrollBars.Vertical
        };
        private bool haciaAtras;

        // Morado claro: marca en la tabla la transacción que se está revisando (no se usa para otra cosa).
        private static readonly Color MoradoNavegacion = Color.FromArgb(200, 175, 240);

        public PestanaHistorial(GestorOperaciones gestor)
        {
            this.gestor = gestor;
            BackColor = Estilo.Fondo;

            tabla.MultiSelect = false;
            tabla.DefaultCellStyle.SelectionBackColor = MoradoNavegacion;
            tabla.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Clic en una fila: el cursor de la lista doble se mueve a esa transacción.
            tabla.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                string? id = tabla.Rows[e.RowIndex].Cells[1].Value?.ToString();
                if (id != null && gestor.Historial.IrA(id))
                    MostrarActual();
            };

            FlowLayoutPanel lateral = Estilo.PanelLateral();
            lateral.Controls.Add(Estilo.Etiqueta("Ver todo", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("⬇ De la primera a la última", Estilo.Historial, (s, e) => { haciaAtras = false; Actualizar(); }));
            lateral.Controls.Add(Estilo.Boton("⬆ De la última a la primera", Estilo.Historial, (s, e) => { haciaAtras = true; Actualizar(); }));
            lateral.Controls.Add(Estilo.Etiqueta("Una por una", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("◀ Anterior", Estilo.Historial, (s, e) => Mover(atras: true)));
            lateral.Controls.Add(Estilo.Boton("Siguiente ▶", Estilo.Historial, (s, e) => Mover(atras: false)));
            lateral.Controls.Add(lblPosicion);
            lateral.Controls.Add(txtActual);

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            lblSentido.Dock = DockStyle.Top;
            lblSentido.Height = 30;
            centro.Controls.Add(tabla);
            centro.Controls.Add(lblSentido);

            Controls.Add(centro);
            Controls.Add(lateral);
            Controls.Add(Estilo.Encabezado("Historial  ·  LISTA DOBLE",
                "Recorre los movimientos. Morado: la que está revisando. Rojo: no se pudo enviar. Gris: revertida.",
                Estilo.Historial));
        }

        public void Actualizar()
        {
            List<Operacion> lista = haciaAtras ? gestor.Historial.ComoListaAtras() : gestor.Historial.ComoListaAdelante();
            int total = lista.Count;

            tabla.SuspendLayout();
            tabla.Rows.Clear();
            int sinEnviar = 0;
            for (int i = 0; i < total; i++)
            {
                int posicion = haciaAtras ? total - i : i + 1;   // cada operación conserva su número
                int fila = tabla.Rows.Add(Estilo.FilaOperacion(posicion, lista[i]));

                // Colores: ROJO = no se pudo enviar (agencia sin conexión); GRIS = revertida.
                Estilo.ColorearPorEstado(tabla.Rows[fila], lista[i], Estilo.ColumnaEstado);
                if (lista[i].Estado == EstadoOperacion.PendienteEnvio)
                    sinEnviar++;
            }
            tabla.ResumeLayout();

            lblSentido.Text = total == 0
                ? "Todavía no hay movimientos."
                : (haciaAtras ? "⬆ De la última a la primera: " : "⬇ De la primera a la última: ") + total + " movimientos" +
                  (sinEnviar > 0 ? $"   ·   🔴 En rojo: {sinEnviar} sin enviar por falta de conexión (ver pestaña 5)" : "");

            MostrarActual();
        }

        private void Mover(bool atras)
        {
            Operacion? op = atras ? gestor.Historial.MoverAtras() : gestor.Historial.MoverAdelante();
            if (op == null && !gestor.Historial.EstaVacia())
                MessageBox.Show(atras ? "Ya está en la primera." : "Ya está en la última.",
                    "Fin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MostrarActual();
        }

        private void MostrarActual()
        {
            Operacion? actual = gestor.Historial.ObtenerActual();
            if (actual == null)
            {
                lblPosicion.Text = "Sin movimientos.";
                txtActual.Text = "";
                return;
            }

            lblPosicion.Text = $"{gestor.Historial.PosicionActual()} de {gestor.Historial.Contar()}";
            txtActual.Text = actual.Detalle();
            ResaltarEnTabla(actual.NumeroOperacion);
        }

        // Marca en morado claro la fila que se está revisando y la mantiene a la vista.
        private void ResaltarEnTabla(string id)
        {
            foreach (DataGridViewRow fila in tabla.Rows)
            {
                if (fila.Cells[1].Value?.ToString() != id)
                    continue;

                tabla.ClearSelection();
                fila.Selected = true;
                tabla.CurrentCell = fila.Cells[1];

                if (!fila.Displayed)
                    tabla.FirstDisplayedScrollingRowIndex = Math.Max(0, fila.Index - 3);
                return;
            }
        }
    }
}
