namespace PrototipoCajaArequipa
{
    // Red FICTICIA de agencias para la simulación, con ciudades conocidas del Perú.
    // Los tiempos de enlace (ms) son inventados: sirven para mostrar cómo el grafo elige
    // la ruta más rápida, no son datos reales.
    public static class CatalogoAgencias
    {
        public const string Sede = "Sede Central";

        public static GrafoAgencias CrearRed()
        {
            GrafoAgencias grafo = new GrafoAgencias();

            // Vértices (x, y = posición en el dibujo, de norte a sur).
            // Colca es una zona rural con conectividad intermitente: empieza sin conexión.
            grafo.AgregarAgencia(new Agencia(Sede, true, 560, 390, esSede: true));   // en Arequipa
            grafo.AgregarAgencia(new Agencia("Piura", true, 60, 20));
            grafo.AgregarAgencia(new Agencia("Chiclayo", true, 110, 100));
            grafo.AgregarAgencia(new Agencia("Trujillo", true, 180, 180));
            grafo.AgregarAgencia(new Agencia("Lima", true, 280, 270));
            grafo.AgregarAgencia(new Agencia("Ica", true, 350, 370));
            grafo.AgregarAgencia(new Agencia("Cusco", true, 500, 200));
            grafo.AgregarAgencia(new Agencia("Colca", false, 430, 300));
            grafo.AgregarAgencia(new Agencia("Puno", true, 670, 280));
            grafo.AgregarAgencia(new Agencia("Tacna", true, 640, 460));

            // Aristas (enlaces de comunicación) con su tiempo de respuesta en ms.
            grafo.Conectar(Sede, "Lima", 30);
            grafo.Conectar(Sede, "Ica", 35);
            grafo.Conectar(Sede, "Cusco", 25);
            grafo.Conectar(Sede, "Colca", 40);
            grafo.Conectar(Sede, "Puno", 20);
            grafo.Conectar(Sede, "Tacna", 15);
            grafo.Conectar("Lima", "Ica", 10);
            grafo.Conectar("Lima", "Trujillo", 15);
            grafo.Conectar("Lima", "Cusco", 35);
            grafo.Conectar("Trujillo", "Chiclayo", 8);
            grafo.Conectar("Trujillo", "Cusco", 55);
            grafo.Conectar("Chiclayo", "Piura", 10);
            grafo.Conectar("Cusco", "Puno", 25);
            grafo.Conectar("Cusco", "Colca", 45);
            grafo.Conectar("Puno", "Tacna", 30);

            return grafo;
        }
    }
}
