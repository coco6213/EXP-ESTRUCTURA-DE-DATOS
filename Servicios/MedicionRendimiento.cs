using System.Diagnostics;

namespace PrototipoCajaArequipa
{
    public class FilaMedicion
    {
        public int Cantidad { get; set; }
        public long MsArregloOrdenado { get; set; }
        public long MovimientosArreglo { get; set; }
        public long MsArbol { get; set; }
        public double ComparacionesLinealPromedio { get; set; }
        public double ComparacionesArbolPromedio { get; set; }
        public int AlturaArbol { get; set; }
    }

    // Compara, con datos ficticios, el enfoque estático del caso (arreglo ordenado que se reordena
    // en cada inserción) contra el árbol de búsqueda binaria. Usa estructuras temporales: no
    // modifica los datos del programa.
    public static class MedicionRendimiento
    {
        public static FilaMedicion Medir(int cantidad, int consultas = 300)
        {
            GeneradorTransacciones generador = new GeneradorTransacciones(cantidad);
            ArbolOperaciones arbol = new ArbolOperaciones();
            Operacion[] operaciones = new Operacion[cantidad];
            DateTime ahora = DateTime.Now;

            // Datos de prueba: números únicos que llegan en desorden, como cuando muchas agencias
            // envían operaciones a la vez (el árbol detecta los repetidos).
            ArbolOperaciones control = new ArbolOperaciones();
            for (int i = 0; i < cantidad; i++)
            {
                Operacion op;
                do { op = new Operacion(generador.NuevoNumero(), TipoOperacion.Recarga, "Cayma", null, 10m, ahora); }
                while (!control.Insertar(op));
                operaciones[i] = op;
            }

            FilaMedicion fila = new FilaMedicion { Cantidad = cantidad };

            // A) Arreglo estático ordenado: cada inserción corre a la derecha los elementos mayores.
            string[] arreglo = new string[cantidad];
            int usados = 0;
            long movimientos = 0;
            Stopwatch reloj = Stopwatch.StartNew();
            foreach (Operacion op in operaciones)
            {
                int j = usados;
                while (j > 0 && ArbolOperaciones.Comparar(arreglo[j - 1], op.NumeroOperacion) > 0)
                {
                    arreglo[j] = arreglo[j - 1];   // mover un lugar para hacer espacio
                    j--;
                    movimientos++;
                }
                arreglo[j] = op.NumeroOperacion;
                usados++;
            }
            reloj.Stop();
            fila.MsArregloOrdenado = reloj.ElapsedMilliseconds;
            fila.MovimientosArreglo = movimientos;

            // B) Árbol de búsqueda binaria: cada inserción solo baja por una rama.
            reloj.Restart();
            foreach (Operacion op in operaciones)
                arbol.Insertar(op);
            reloj.Stop();
            fila.MsArbol = reloj.ElapsedMilliseconds;
            fila.AlturaArbol = arbol.Altura();

            // C) Consultas por código: lineal (en orden de llegada) vs. árbol.
            Random azar = new Random(1);
            long sumaLineal = 0, sumaArbol = 0;
            for (int k = 0; k < consultas; k++)
            {
                string buscado = operaciones[azar.Next(cantidad)].NumeroOperacion;

                int pasos = 0;
                foreach (Operacion op in operaciones)
                {
                    pasos++;
                    if (op.NumeroOperacion == buscado) break;
                }
                sumaLineal += pasos;

                arbol.Buscar(buscado, out int comparaciones);
                sumaArbol += comparaciones;
            }

            fila.ComparacionesLinealPromedio = (double)sumaLineal / consultas;
            fila.ComparacionesArbolPromedio = (double)sumaArbol / consultas;
            return fila;
        }
    }
}
