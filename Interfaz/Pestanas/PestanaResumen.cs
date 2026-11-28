namespace PrototipoCajaArequipa
{
    // PESTAÑA 7 – RESUMEN: cuántos elementos tiene cada estructura y cómo se conectan.
    internal class PestanaResumen : UserControl, IPestana
    {
        private readonly GestorOperaciones gestor;
        private readonly FlowLayoutPanel tarjetas = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 270, Padding = new Padding(16), AutoScroll = true };
        private readonly List<(Label Valor, Func<int> Leer)> valores = new List<(Label, Func<int>)>();

        public PestanaResumen(GestorOperaciones gestor)
        {
            this.gestor = gestor;
            BackColor = Estilo.Fondo;

            Tarjeta("Esperando", "Cola", Estilo.Cola, () => gestor.EnEspera);
            Tarjeta("Activas", "Lista simple", Estilo.Resumen, () => gestor.Registro.ContarOperaciones());
            Tarjeta("Para buscar", "Árbol binario", Estilo.Arbol, () => gestor.Arbol.Cantidad);
            Tarjeta("En el historial", "Lista doble", Estilo.Historial, () => gestor.Historial.Contar());
            Tarjeta("Se pueden revertir", "Pila", Estilo.Pila, () => gestor.Reversibles.Cantidad);
            Tarjeta("Por reenviar", "Lista circular", Estilo.Reintentos, () => gestor.Reintentos.Contar());
            Tarjeta("Agencias sin conexión", "Grafo", Estilo.Grafo, () => gestor.AgenciasSinConexion());

            Label ciclo = new Label
            {
                Dock = DockStyle.Fill, Font = Estilo.Subtitulo, ForeColor = Estilo.Texto, Padding = new Padding(24, 8, 24, 8),
                Text =
                    "Recorrido de una operación:" + Environment.NewLine + Environment.NewLine +
                    "1. Llega y espera en la COLA." + Environment.NewLine +
                    "2. Se atiende y se guarda en la LISTA SIMPLE, el ÁRBOL y la LISTA DOBLE." + Environment.NewLine +
                    "3. Si se puede revertir, entra a la PILA." + Environment.NewLine +
                    "4. Se envía a su agencia por el GRAFO. Si no hay conexión, espera en la LISTA CIRCULAR."
            };

            Controls.Add(ciclo);
            Controls.Add(tarjetas);
            Controls.Add(Estilo.Encabezado("Resumen", "Cuántas operaciones hay en cada parte del sistema.", Estilo.Resumen));
        }

        private void Tarjeta(string titulo, string estructura, Color color, Func<int> leer)
        {
            Panel tarjeta = new Panel { Width = 230, Height = 110, BackColor = Estilo.Suave(color, 0.82), Margin = new Padding(8) };
            Panel franja = new Panel { Dock = DockStyle.Left, Width = 8, BackColor = color };
            Label valor = new Label { Text = "0", Font = Estilo.Grande, ForeColor = color, Location = new Point(20, 10), AutoSize = true };
            Label lblTitulo = new Label { Text = titulo, Font = Estilo.Negrita, ForeColor = Estilo.Texto, Location = new Point(22, 58), AutoSize = true };
            Label lblEstructura = new Label { Text = estructura, Font = Estilo.Normal, ForeColor = Estilo.TextoSuave, Location = new Point(22, 80), AutoSize = true };

            tarjeta.Controls.Add(valor);
            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblEstructura);
            tarjeta.Controls.Add(franja);
            tarjetas.Controls.Add(tarjeta);
            valores.Add((valor, leer));
        }

        public void Actualizar()
        {
            foreach (var (valor, leer) in valores)
                valor.Text = leer().ToString("N0");
        }
    }
}
