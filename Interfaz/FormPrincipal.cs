namespace PrototipoCajaArequipa
{
    // Ventana principal: una pestaña de color por cada estructura de datos.
    public class FormPrincipal : Form
    {
        private readonly GestorOperaciones gestor = new GestorOperaciones();
        private readonly TabControl pestanas = new TabControl();
        private readonly List<Color> colores = new List<Color>();
        private readonly ToolStripStatusLabel estado = new ToolStripStatusLabel();

        public FormPrincipal()
        {
            Text = "Caja Arequipa – Prototipo de billetera móvil (simulación académica, datos ficticios)";
            Width = 1320;
            Height = 780;
            MinimumSize = new Size(1080, 680);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;   // abre a pantalla completa para ver todas las columnas
            BackColor = Estilo.Fondo;
            Font = Estilo.Normal;

            pestanas.Dock = DockStyle.Fill;
            pestanas.DrawMode = TabDrawMode.OwnerDrawFixed;
            pestanas.SizeMode = TabSizeMode.Fixed;
            pestanas.ItemSize = new Size(168, 38);
            pestanas.Padding = new Point(12, 6);
            pestanas.DrawItem += DibujarPestana;
            pestanas.SelectedIndexChanged += (s, e) => ActualizarPestanaActual();

            Agregar("1. Llegadas", Estilo.Cola, new PestanaCola(gestor, MostrarEstado));
            Agregar("2. Buscar", Estilo.Arbol, new PestanaArbol(gestor));
            Agregar("3. Historial", Estilo.Historial, new PestanaHistorial(gestor));
            Agregar("4. Revertir", Estilo.Pila, new PestanaPila(gestor, MostrarEstado));
            Agregar("5. Reintentos", Estilo.Reintentos, new PestanaReintentos(gestor, MostrarEstado));
            Agregar("6. Agencias", Estilo.Grafo, new PestanaGrafo(gestor, MostrarEstado));
            Agregar("7. Resumen", Estilo.Resumen, new PestanaResumen(gestor));

            StatusStrip barra = new StatusStrip { BackColor = Color.White };
            estado.Text = "Listo. Empiece en la pestaña 1.";
            barra.Items.Add(estado);

            Controls.Add(pestanas);
            Controls.Add(barra);

            // Se actualiza cuando la ventana ya se muestra (antes, la pestaña aún no está lista).
            Shown += (s, e) => ActualizarPestanaActual();
        }

        private void Agregar(string titulo, Color color, UserControl contenido)
        {
            TabPage pagina = new TabPage(titulo) { BackColor = Estilo.Fondo };
            contenido.Dock = DockStyle.Fill;
            pagina.Controls.Add(contenido);
            pestanas.TabPages.Add(pagina);
            colores.Add(color);
        }

        private void ActualizarPestanaActual()
        {
            if (pestanas.SelectedTab?.Controls.Count > 0 && pestanas.SelectedTab.Controls[0] is IPestana p)
                p.Actualizar();
        }

        private void MostrarEstado(string mensaje)
        {
            estado.Text = DateTime.Now.ToString("HH:mm:ss") + "  " + mensaje;
        }

        // Dibuja cada pestaña con su color: intenso si está seleccionada, suave si no.
        private void DibujarPestana(object? sender, DrawItemEventArgs e)
        {
            Color color = colores[e.Index];
            bool seleccionada = e.Index == pestanas.SelectedIndex;
            Rectangle area = e.Bounds;

            using (SolidBrush fondo = new SolidBrush(seleccionada ? color : Estilo.Suave(color, 0.78)))
                e.Graphics.FillRectangle(fondo, area);

            TextRenderer.DrawText(e.Graphics, pestanas.TabPages[e.Index].Text,
                seleccionada ? Estilo.Negrita : Estilo.Normal, area,
                seleccionada ? Color.White : Estilo.Texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
