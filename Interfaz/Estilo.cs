namespace PrototipoCajaArequipa
{
    // Colores, letras y "piezas" reutilizables de la interfaz.
    // Cada pestaña tiene su propio color para que la presentación sea ordenada y fácil de seguir.
    internal static class Estilo
    {
        public static readonly Color Fondo = Color.FromArgb(246, 247, 251);
        public static readonly Color Texto = Color.FromArgb(38, 44, 58);
        public static readonly Color TextoSuave = Color.FromArgb(96, 104, 120);
        public static readonly Color Exito = Color.FromArgb(46, 160, 90);
        public static readonly Color Error = Color.FromArgb(210, 70, 70);

        // Un color por estructura.
        public static readonly Color Cola = Color.FromArgb(66, 133, 244);        // azul
        public static readonly Color Arbol = Color.FromArgb(46, 170, 110);       // verde esmeralda
        public static readonly Color Historial = Color.FromArgb(142, 90, 200);   // violeta
        public static readonly Color Pila = Color.FromArgb(184, 140, 84);        // crema / caramelo (el rojo se reserva para errores)
        public static readonly Color Grafo = Color.FromArgb(0, 162, 175);        // turquesa
        public static readonly Color Reintentos = Color.FromArgb(240, 160, 40);  // ámbar
        public static readonly Color Resumen = Color.FromArgb(84, 110, 140);     // azul pizarra

        public static readonly Font Titulo = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font Subtitulo = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font Normal = new Font("Segoe UI", 9.75f, FontStyle.Regular);
        public static readonly Font Negrita = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        public static readonly Font Grande = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font Mono = new Font("Consolas", 9.75f, FontStyle.Regular);

        // Versión clara de un color (para fondos).
        public static Color Suave(Color c, double cuanto = 0.85)
        {
            return Color.FromArgb(
                (int)(c.R + (255 - c.R) * cuanto),
                (int)(c.G + (255 - c.G) * cuanto),
                (int)(c.B + (255 - c.B) * cuanto));
        }

        // Franja superior de cada pestaña: título y explicación sencilla de la estructura.
        public static Panel Encabezado(string titulo, string explicacion, Color color)
        {
            Panel panel = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = color, Padding = new Padding(18, 8, 18, 6) };

            Label lblExplicacion = new Label
            {
                Text = explicacion, Dock = DockStyle.Fill, ForeColor = Color.White,
                Font = Subtitulo, AutoEllipsis = true
            };
            Label lblTitulo = new Label
            {
                Text = titulo, Dock = DockStyle.Top, Height = 34, ForeColor = Color.White, Font = Titulo
            };

            panel.Controls.Add(lblExplicacion);
            panel.Controls.Add(lblTitulo);
            return panel;
        }

        public static Button Boton(string texto, Color color, EventHandler alHacerClic, int ancho = 250)
        {
            Button boton = new Button
            {
                Text = texto, Width = ancho, Height = 36, BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = Negrita, Cursor = Cursors.Hand, Margin = new Padding(0, 4, 0, 4)
            };
            boton.FlatAppearance.BorderSize = 0;
            boton.Click += alHacerClic;
            return boton;
        }

        public static Label Etiqueta(string texto, Font? fuente = null, int ancho = 250)
        {
            return new Label
            {
                Text = texto, Width = ancho, AutoSize = false, Height = fuente == Negrita ? 24 : 22,
                Font = fuente ?? Normal, ForeColor = Texto, Margin = new Padding(0, 6, 0, 0)
            };
        }

        // Panel lateral donde van los botones y campos de cada pestaña.
        public static FlowLayoutPanel PanelLateral(int ancho = 290)
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Left, Width = ancho, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                AutoScroll = true, Padding = new Padding(16, 12, 12, 12), BackColor = Color.White
            };
        }

        public static DataGridView Tabla(Color color, params (string Titulo, int Ancho)[] columnas)
        {
            DataGridView tabla = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Fondo, BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34, Font = Normal, GridColor = Color.FromArgb(225, 228, 236)
            };
            tabla.ColumnHeadersDefaultCellStyle.BackColor = color;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.Font = Negrita;
            tabla.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            tabla.DefaultCellStyle.SelectionBackColor = Suave(color, 0.6);
            tabla.DefaultCellStyle.SelectionForeColor = Texto;
            tabla.AlternatingRowsDefaultCellStyle.BackColor = Suave(color, 0.93);
            tabla.RowTemplate.Height = 26;

            foreach (var (titulo, ancho) in columnas)
            {
                int i = tabla.Columns.Add(titulo, titulo);
                if (ancho > 0) tabla.Columns[i].Width = ancho;
                else tabla.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            return tabla;
        }

        public static TextBox CampoTexto(int ancho = 250)
        {
            return new TextBox { Width = ancho, Font = Normal, Margin = new Padding(0, 2, 0, 2) };
        }

        public static ComboBox Lista(int ancho = 250)
        {
            return new ComboBox { Width = ancho, Font = Normal, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 0, 2) };
        }

        // Llena una fila de tabla con los datos básicos de una operación.
        public static object[] FilaOperacion(int posicion, Operacion op)
        {
            return new object[]
            {
                posicion, op.NumeroOperacion, op.Dni, op.EsPreferencial ? "★ Preferencial" : "General",
                op.NombreTipo(), op.AgenciaOrigen, op.AgenciaDestino ?? "—", op.MontoTexto(), op.HoraTexto(), op.NombreEstado()
            };
        }

        // Orden pedido por el grupo: llegada, ID, DNI, tipo de cliente, tipo, origen, destino, monto, hora y estado.
        public static readonly (string, int)[] ColumnasOperacion =
        {
            ("#", 40), ("ID", 60), ("DNI", 70), ("Cliente", 115), ("Tipo", 125), ("Origen", 110),
            ("Destino", 110), ("Monto", 95), ("Hora", 70), ("Estado", 0)
        };

        public const int ColumnaEstado = 9;   // posición de "Estado" en ColumnasOperacion

        // Fondo para los clientes preferenciales (celeste pálido = prioridad, van primero).
        public static readonly Color CelestePreferencial = Color.FromArgb(212, 235, 252);

        // Mismos colores en todas las pestañas:
        //   En cola            -> la palabra "En cola" en letras rojas (aún no se realiza).
        //   Pendiente de envío -> toda la fila en rojo (no se pudo enviar por falta de conexión).
        //   Revertida          -> letras grises.
        //   Enviada            -> la palabra "Enviada" en verde.
        public static void ColorearPorEstado(DataGridViewRow fila, Operacion op, int columnaEstado)
        {
            switch (op.Estado)
            {
                case EstadoOperacion.EnCola:
                    fila.Cells[columnaEstado].Style.ForeColor = Error;
                    fila.Cells[columnaEstado].Style.Font = Negrita;
                    break;
                case EstadoOperacion.PendienteEnvio:
                    fila.DefaultCellStyle.BackColor = Suave(Error, 0.72);
                    fila.DefaultCellStyle.ForeColor = Color.FromArgb(150, 20, 20);
                    break;
                case EstadoOperacion.Revertida:
                    fila.DefaultCellStyle.ForeColor = Color.Gray;
                    break;
                case EstadoOperacion.Enviada:
                    fila.Cells[columnaEstado].Style.ForeColor = Exito;   // verde: enviada correctamente
                    fila.Cells[columnaEstado].Style.Font = Negrita;
                    break;
            }
        }
    }

    // Toda pestaña sabe refrescar sus datos cuando el usuario entra en ella.
    internal interface IPestana
    {
        void Actualizar();
    }
}
