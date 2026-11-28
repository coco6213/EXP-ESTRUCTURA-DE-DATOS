using System.Drawing.Drawing2D;

namespace PrototipoCajaArequipa
{
    // PESTAÑA 5 – GRAFO: red de agencias con enlaces ponderados y ruta mínima (Dijkstra).
    internal class PestanaGrafo : UserControl, IPestana
    {
        private readonly GestorOperaciones gestor;
        private readonly Action<string> avisar;
        private readonly PanelDibujo lienzo = new PanelDibujo();
        private readonly ComboBox cboAgencia = Estilo.Lista();
        private readonly ComboBox cboDestino = Estilo.Lista();
        private readonly Label lblRuta = Estilo.Etiqueta("", Estilo.Normal, 255);
        private ResultadoRuta? rutaResaltada;

        private const int AnchoBase = 720, AltoBase = 490, Radio = 26;

        public PestanaGrafo(GestorOperaciones gestor, Action<string> avisar)
        {
            this.gestor = gestor;
            this.avisar = avisar;
            BackColor = Estilo.Fondo;
            lblRuta.Height = 90;

            foreach (string a in gestor.AgenciasOperativas()) { cboAgencia.Items.Add(a); cboDestino.Items.Add(a); }
            cboAgencia.SelectedItem = "Lima";
            cboDestino.SelectedItem = "Piura";

            FlowLayoutPanel lateral = Estilo.PanelLateral();
            lateral.Controls.Add(Estilo.Etiqueta("Conexión", Estilo.Negrita));
            lateral.Controls.Add(cboAgencia);
            lateral.Controls.Add(Estilo.Boton("🔌 Conectar / desconectar", Estilo.Grafo, CambiarConexion));
            lateral.Controls.Add(Estilo.Etiqueta("Ruta desde la Sede", Estilo.Negrita));
            lateral.Controls.Add(cboDestino);
            lateral.Controls.Add(Estilo.Boton("🧭 Calcular ruta", Estilo.Grafo, CalcularRuta));
            lateral.Controls.Add(lblRuta);
            lateral.Controls.Add(Leyenda("● Conectada", Estilo.Grafo));
            lateral.Controls.Add(Leyenda("● Sin conexión", Estilo.Error));
            lateral.Controls.Add(Leyenda("● Ruta más rápida", Color.FromArgb(220, 160, 0)));
            lateral.Controls.Add(Estilo.Etiqueta("Número en la línea = tiempo (ms)"));

            lienzo.Dock = DockStyle.Fill;
            lienzo.BackColor = Color.White;
            lienzo.Paint += Dibujar;
            lienzo.MouseClick += ClicEnLienzo;
            lienzo.Resize += (s, e) => lienzo.Invalidate();

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            centro.Controls.Add(lienzo);

            Controls.Add(centro);
            Controls.Add(lateral);
            Controls.Add(Estilo.Encabezado("Agencias  ·  GRAFO",
                "Busca el camino más rápido desde la Sede. Haga clic en una agencia para desconectarla.",
                Estilo.Grafo));
        }

        private static Label Leyenda(string texto, Color color)
        {
            Label etiqueta = Estilo.Etiqueta(texto, Estilo.Negrita);
            etiqueta.ForeColor = color;
            return etiqueta;
        }

        public void Actualizar()
        {
            lienzo.Invalidate();
        }

        private void CambiarConexion(object? sender, EventArgs e)
        {
            if (cboAgencia.SelectedItem is string nombre)
                Alternar(nombre);
        }

        private void Alternar(string nombre)
        {
            gestor.CambiarConexion(nombre);
            Agencia? a = gestor.Red.BuscarAgencia(nombre);
            avisar($"La agencia {nombre} ahora está {a?.EstadoTexto().ToUpper()}.");
            rutaResaltada = null;
            lblRuta.Text = "";
            lienzo.Invalidate();
        }

        private void CalcularRuta(object? sender, EventArgs e)
        {
            if (cboDestino.SelectedItem is not string destino)
                return;

            rutaResaltada = gestor.Red.RutaMinima(CatalogoAgencias.Sede, destino);
            lblRuta.Text = rutaResaltada.Alcanzable
                ? string.Join(" → ", rutaResaltada.Camino) + Environment.NewLine + $"Tiempo: {rutaResaltada.CostoTotal} ms"
                : "❌ Sin ruta: " + rutaResaltada.Motivo + "." + Environment.NewLine + "Se reintentará en la pestaña 5 (Reintentos).";
            lienzo.Invalidate();
        }

        private Point Posicion(Agencia a)
        {
            float ex = Math.Max(0.5f, (lienzo.Width - 2f * Radio) / AnchoBase);
            float ey = Math.Max(0.5f, (lienzo.Height - 2f * Radio) / AltoBase);
            return new Point(Radio + (int)(a.X * ex), Radio + (int)(a.Y * ey));
        }

        private void ClicEnLienzo(object? sender, MouseEventArgs e)
        {
            foreach (Agencia a in gestor.Red.Agencias)
            {
                Point p = Posicion(a);
                int dx = e.X - p.X, dy = e.Y - p.Y;
                if (dx * dx + dy * dy <= Radio * Radio)
                {
                    if (a.EsSede)
                        MessageBox.Show("La Sede siempre está conectada.", "Sede Central", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        Alternar(a.Nombre);
                    return;
                }
            }
        }

        private bool EnRuta(string a, string b)
        {
            if (rutaResaltada == null || !rutaResaltada.Alcanzable) return false;
            List<string> c = rutaResaltada.Camino;
            for (int i = 0; i + 1 < c.Count; i++)
            {
                if ((c[i] == a && c[i + 1] == b) || (c[i] == b && c[i + 1] == a))
                    return true;
            }
            return false;
        }

        private void Dibujar(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            IReadOnlyList<Agencia> agencias = gestor.Red.Agencias;
            Color dorado = Color.FromArgb(245, 180, 0);

            // 1) Enlaces (aristas) con su peso.
            foreach (var (o, d, peso) in gestor.Red.Enlaces())
            {
                Point p1 = Posicion(agencias[o]), p2 = Posicion(agencias[d]);
                bool resaltar = EnRuta(agencias[o].Nombre, agencias[d].Nombre);
                bool cortado = !agencias[o].Conectada || !agencias[d].Conectada;

                using Pen lapiz = new Pen(resaltar ? dorado : cortado ? Color.FromArgb(225, 200, 200) : Color.FromArgb(170, 180, 195), resaltar ? 5 : 2);
                if (cortado && !resaltar) lapiz.DashStyle = DashStyle.Dash;
                g.DrawLine(lapiz, p1, p2);

                Point medio = new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
                string texto = peso + " ms";
                SizeF tam = g.MeasureString(texto, Estilo.Normal);
                g.FillRectangle(Brushes.White, medio.X - tam.Width / 2, medio.Y - tam.Height / 2, tam.Width, tam.Height);
                g.DrawString(texto, Estilo.Normal, new SolidBrush(Estilo.TextoSuave), medio.X - tam.Width / 2, medio.Y - tam.Height / 2);
            }

            // 2) Agencias (vértices).
            foreach (Agencia a in agencias)
            {
                Point p = Posicion(a);
                bool enRuta = rutaResaltada != null && rutaResaltada.Alcanzable && rutaResaltada.Camino.Contains(a.Nombre);
                Color relleno = a.EsSede ? Estilo.Resumen : a.Conectada ? Estilo.Grafo : Estilo.Error;

                Rectangle circulo = new Rectangle(p.X - Radio, p.Y - Radio, 2 * Radio, 2 * Radio);
                using (SolidBrush b = new SolidBrush(relleno)) g.FillEllipse(b, circulo);
                using (Pen borde = new Pen(enRuta ? dorado : Color.White, enRuta ? 5 : 3)) g.DrawEllipse(borde, circulo);

                string inicial = a.EsSede ? "SC" : a.Nombre.Substring(0, 2).ToUpper();
                TextRenderer.DrawText(g, inicial, Estilo.Negrita, circulo, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                string etiqueta = a.Nombre + (a.Conectada ? "" : " (sin conexión)");
                SizeF tam = g.MeasureString(etiqueta, Estilo.Negrita);
                g.DrawString(etiqueta, Estilo.Negrita, new SolidBrush(Estilo.Texto), p.X - tam.Width / 2, p.Y + Radio + 2);
            }
        }

        // Panel con doble búfer para que el dibujo no parpadee.
        private class PanelDibujo : Panel
        {
            public PanelDibujo()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }
    }
}
