namespace PrototipoCajaArequipa
{
    // PESTAÑA 5 – LISTA CIRCULAR: temporizador de reintentos para agencias con conectividad intermitente.
    internal class PestanaReintentos : UserControl, IPestana
    {
        private readonly GestorOperaciones gestor;
        private readonly Action<string> avisar;
        private readonly DataGridView tabla = Estilo.Tabla(Estilo.Reintentos,
            ("#", 45), ("ID", 70), ("DNI", 75), ("Tipo", 130), ("Enviar a", 120), ("Monto", 100), ("Motivo", 0));
        private readonly ListBox bitacora = new ListBox { Dock = DockStyle.Bottom, Height = 190, Font = Estilo.Mono, HorizontalScrollbar = true };
        private readonly Label lblAviso = new Label
        {
            Dock = DockStyle.Top, Height = 46, Font = Estilo.Negrita, Padding = new Padding(12, 0, 12, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };
        private readonly Label lblCirculo = Estilo.Etiqueta("", Estilo.Negrita, 900);
        private readonly CheckBox chkAutomatico = new CheckBox { Text = "Reintentar solo cada 5 segundos", Width = 255, Font = Estilo.Normal };
        private readonly System.Windows.Forms.Timer temporizador = new System.Windows.Forms.Timer { Interval = 5000 };
        private int ronda;

        public PestanaReintentos(GestorOperaciones gestor, Action<string> avisar)
        {
            this.gestor = gestor;
            this.avisar = avisar;
            BackColor = Estilo.Fondo;

            temporizador.Tick += (s, e) => EjecutarRonda(automatica: true);
            chkAutomatico.CheckedChanged += (s, e) => temporizador.Enabled = chkAutomatico.Checked;

            FlowLayoutPanel lateral = Estilo.PanelLateral();
            lateral.Controls.Add(Estilo.Etiqueta("Reintentar", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("🔁 Reintentar ahora", Estilo.Reintentos, (s, e) => EjecutarRonda(automatica: false)));
            lateral.Controls.Add(chkAutomatico);
            lateral.Controls.Add(Estilo.Etiqueta("Cada ronda revisa a todos una sola vez."));
            lateral.Controls.Add(Estilo.Etiqueta("Para conectar una agencia, use la"));
            lateral.Controls.Add(Estilo.Etiqueta("pestaña 6 (Agencias)."));
            lateral.Controls.Add(Estilo.Boton("🧹 Limpiar registro", Estilo.Resumen, (s, e) => bitacora.Items.Clear()));

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            lblCirculo.Dock = DockStyle.Top;
            lblCirculo.Height = 30;
            centro.Controls.Add(tabla);
            centro.Controls.Add(lblCirculo);
            centro.Controls.Add(lblAviso);
            centro.Controls.Add(bitacora);

            Controls.Add(centro);
            Controls.Add(lateral);
            Controls.Add(Estilo.Encabezado("Reintentos  ·  LISTA CIRCULAR",
                "Vuelve a enviar las operaciones a agencias sin conexión. Después de la última, sigue la primera.",
                Estilo.Reintentos));
        }

        public void Actualizar()
        {
            List<Operacion> pendientes = gestor.Reintentos.ComoLista();
            tabla.Rows.Clear();
            for (int i = 0; i < pendientes.Count; i++)
            {
                Operacion op = pendientes[i];
                tabla.Rows.Add(i + 1, op.NumeroOperacion, op.Dni, op.NombreTipo(), op.AgenciaSincronizacion,
                    op.MontoTexto(), gestor.MotivoPendiente(op));
            }

            // Aviso: con qué agencias no hay conexión ahora mismo.
            List<string> sinConexion = gestor.NombresSinConexion();
            if (sinConexion.Count == 0)
            {
                lblAviso.Text = "✅ Todas las agencias tienen conexión.";
                lblAviso.BackColor = Estilo.Suave(Estilo.Exito, 0.8);
                lblAviso.ForeColor = Color.FromArgb(20, 100, 50);
            }
            else
            {
                lblAviso.Text = "⚠ No hay conexión con: " + string.Join(", ", sinConexion) +
                                ". Sus operaciones esperan aquí hasta que vuelva la conexión.";
                lblAviso.BackColor = Estilo.Suave(Estilo.Error, 0.78);
                lblAviso.ForeColor = Color.FromArgb(150, 20, 20);
            }

            string? primera = gestor.Reintentos.PrimeraOperacion();
            lblCirculo.Text = primera == null
                ? "No hay envíos pendientes."
                : $"Pendientes: {pendientes.Count}   ·   Después de la última vuelve a {primera}";
        }

        private void EjecutarRonda(bool automatica)
        {
            List<string> pasos = gestor.RondaDeReintentos();
            if (pasos.Count == 0)
            {
                if (!automatica)
                    MessageBox.Show("No hay envíos pendientes.", "Sin pendientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ronda++;
            bitacora.Items.Add($"── Ronda {ronda} ({DateTime.Now:HH:mm:ss}){(automatica ? " automática" : "")} ──");
            foreach (string paso in pasos)
                bitacora.Items.Add("  " + paso);
            bitacora.TopIndex = Math.Max(0, bitacora.Items.Count - 1);

            avisar(pasos[^1]);
            Actualizar();
        }
    }
}
