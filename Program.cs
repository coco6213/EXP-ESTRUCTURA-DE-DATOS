namespace PrototipoCajaArequipa
{
    internal static class Program
    {
        // Punto de inicio: abre la ventana principal con las 7 pestañas.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}
