namespace PrototipoCajaArequipa
{
    // PESTAÑA 2 – ÁRBOL DE BÚSQUEDA BINARIA: busca una operación por su número sin revisar todas.
    internal class PestanaArbol : UserControl, IPestana
    {
        private readonly GestorOperaciones gestor;
        private readonly TextBox txtBuscar = Estilo.CampoTexto();
        private readonly TextBox txtDni = Estilo.CampoTexto();
        private readonly Label lblInfoArbol = Estilo.Etiqueta("", Estilo.Normal, 255);
        // RichTextBox (y no TextBox) porque permite pintar de color la palabra del estado.
        private readonly RichTextBox txtResultado = new RichTextBox
        {
            ReadOnly = true, Dock = DockStyle.Top, Height = 200, Font = Estilo.Normal,
            BackColor = Color.White, ScrollBars = RichTextBoxScrollBars.Vertical, BorderStyle = BorderStyle.None
        };
        // Columnas de la medición: primero el sistema antiguo (arreglo) y luego el árbol.
        private readonly DataGridView tablaMedicion = Estilo.Tabla(Estilo.Arbol,
            ("Transacciones de prueba", 165), ("Antiguo: tiempo (ms)", 150), ("Antiguo: datos movidos", 165),
            ("Árbol: tiempo (ms)", 140), ("Pasos para buscar: uno por uno", 210), ("Pasos para buscar: árbol", 175), ("Niveles del árbol", 0));
        private readonly DataGridView tablaOrden = Estilo.Tabla(Estilo.Arbol, ("ID", 0), ("Estado", 160));

        public PestanaArbol(GestorOperaciones gestor)
        {
            this.gestor = gestor;
            BackColor = Estilo.Fondo;
            lblInfoArbol.Height = 70;

            FlowLayoutPanel lateral = Estilo.PanelLateral();
            lateral.Controls.Add(Estilo.Etiqueta("Buscar por ID", Estilo.Negrita));
            lateral.Controls.Add(txtBuscar);
            lateral.Controls.Add(Estilo.Boton("🔎 Buscar por ID", Estilo.Arbol, Buscar));
            lateral.Controls.Add(Estilo.Etiqueta("Buscar por DNI", Estilo.Negrita));
            lateral.Controls.Add(txtDni);
            lateral.Controls.Add(Estilo.Boton("🔎 Buscar por DNI", Estilo.Suave(Estilo.Arbol, 0.2), BuscarDni));
            lateral.Controls.Add(Estilo.Etiqueta("Árbol", Estilo.Negrita));
            lateral.Controls.Add(lblInfoArbol);
            lateral.Controls.Add(Estilo.Etiqueta("Comparar velocidad", Estilo.Negrita));
            lateral.Controls.Add(Estilo.Boton("📊 Medir", Estilo.Arbol, Medir));

            tablaOrden.Dock = DockStyle.Right;
            tablaOrden.Width = 280;

            // En la tabla de medición los títulos son largos: se dejan en dos líneas para que se lean completos.
            tablaMedicion.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            tablaMedicion.ColumnHeadersHeight = 52;

            Panel abajo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
            abajo.Controls.Add(tablaMedicion);
            abajo.Controls.Add(new Label
            {
                Text = "¿Qué es más rápido? Sistema antiguo de Bruno (arreglo que se reordena) vs. nuestro árbol. Presione \"Medir\".",
                Dock = DockStyle.Top, Height = 24, Font = Estilo.Negrita, ForeColor = Estilo.Texto
            });

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            Panel izquierda = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
            izquierda.Controls.Add(abajo);
            izquierda.Controls.Add(txtResultado);
            centro.Controls.Add(izquierda);
            centro.Controls.Add(tablaOrden);

            Controls.Add(centro);
            Controls.Add(lateral);
            Controls.Add(Estilo.Encabezado("Buscar operación  ·  ÁRBOL BINARIO",
                "Por ID usa el árbol: encuentra la transacción sin revisarlas todas. Por DNI revisa el historial.",
                Estilo.Arbol));
        }

        public void Actualizar()
        {
            lblInfoArbol.Text = $"Operaciones: {gestor.Arbol.Cantidad}" + Environment.NewLine +
                                $"Niveles: {gestor.Arbol.Altura()}" + Environment.NewLine +
                                $"Veces reorganizado: {gestor.Arbol.Reorganizaciones}";

            tablaOrden.Rows.Clear();
            foreach (Operacion op in gestor.Arbol.RecorridoEnOrden())
            {
                int fila = tablaOrden.Rows.Add(op.NumeroOperacion, op.NombreEstado());
                Estilo.ColorearPorEstado(tablaOrden.Rows[fila], op, 1);   // mismos colores que el historial
            }
        }

        private void Buscar(object? sender, EventArgs e)
        {
            string numero = txtBuscar.Text.Trim();
            if (numero == "")
            {
                txtResultado.Text = "Escriba un ID.";
                return;
            }

            Operacion? enArbol = gestor.ConsultarEnArbol(numero, out int pasosArbol);
            gestor.ConsultarLineal(numero, out int pasosLineal);

            string texto = enArbol == null
                ? $"No existe la transacción {numero.ToUpper()}."
                : "✅ Encontrada" + Environment.NewLine + enArbol.Detalle();

            texto += Environment.NewLine + Environment.NewLine +
                     $"Pasos con el árbol: {pasosArbol}" + Environment.NewLine +
                     $"Pasos revisando una por una: {pasosLineal}";

            MostrarResultado(texto);
        }

        // Muestra el texto y pinta cada estado: En cola y Pendiente en rojo, Enviada en verde, Revertida en gris.
        private void MostrarResultado(string texto)
        {
            txtResultado.Text = texto;

            (string Palabra, Color Color)[] estados =
            {
                ("En cola", Estilo.Error),
                ("Pendiente de envío", Estilo.Error),
                ("Enviada", Estilo.Exito),
                ("REVERTIDA", Color.Gray)
            };

            foreach (var (palabra, color) in estados)
            {
                int desde = 0;
                // Se busca solo hasta el final del texto: si la palabra está al final,
                // Find volvería a encontrarla una y otra vez y el programa se congelaría.
                while (desde < txtResultado.TextLength &&
                       (desde = txtResultado.Find(palabra, desde, txtResultado.TextLength, RichTextBoxFinds.MatchCase)) >= 0)
                {
                    txtResultado.SelectionColor = color;
                    txtResultado.SelectionFont = Estilo.Negrita;
                    desde += palabra.Length;
                }
            }

            txtResultado.Select(0, 0);
        }

        // Por DNI no se usa el árbol (está ordenado por ID): se recorre el historial uno por uno.
        private void BuscarDni(object? sender, EventArgs e)
        {
            string? error = gestor.ValidarDni(txtDni.Text);
            if (error != null)
            {
                txtResultado.Text = error;
                return;
            }

            List<Operacion> encontradas = gestor.BuscarPorDni(txtDni.Text, null, null);
            if (encontradas.Count == 0)
            {
                txtResultado.Text = $"No hay transacciones atendidas con el DNI {txtDni.Text.Trim()}.";
                return;
            }

            string texto = $"✅ Transacciones del DNI {txtDni.Text.Trim()}: {encontradas.Count}" + Environment.NewLine +
                           "(Se recorrió el historial uno por uno, porque el árbol está ordenado por ID.)" + Environment.NewLine;
            foreach (Operacion op in encontradas)
                texto += Environment.NewLine + $"ID {op.NumeroOperacion} · {op.NombreTipo()} · {op.MontoTexto()} · " +
                         $"{op.FechaHoraLlegada:dd/MM/yyyy HH:mm} · {op.NombreEstado()}";

            MostrarResultado(texto);
        }

        private void Medir(object? sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            tablaMedicion.Rows.Clear();

            foreach (int n in new[] { 1000, 5000, 20000 })
            {
                FilaMedicion f = MedicionRendimiento.Medir(n);
                tablaMedicion.Rows.Add(f.Cantidad.ToString("N0"), f.MsArregloOrdenado, f.MovimientosArreglo.ToString("N0"),
                    f.MsArbol, f.ComparacionesLinealPromedio.ToString("N1"), f.ComparacionesArbolPromedio.ToString("N1"), f.AlturaArbol);
                Application.DoEvents();
            }

            Cursor = Cursors.Default;
        }
    }
}
