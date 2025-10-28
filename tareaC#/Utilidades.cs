using System;
using System.Linq;

namespace cajeroLite
{
    internal class Utilidades
    {
        //● Un método que valide si un monto es aceptable para operaciones financieras.
        public static bool ValidarMonto(decimal monto)
        {
            if (monto <= 0m)
            {
                IO.MostrarMensaje("MONTO DEBE SER MAYOR A 0", true);
                return false;
            }

            if (monto % 10m != 0m)
            {
                IO.MostrarMensaje("MONTO DEBE SER MULTIPLO DE 10", true);
                return false;
            }

            return true;
        }

        //● Un método que verifique si una opción ingresada corresponde a las opciones del menú.
        public static bool ValidarOpcion(string opcion)
        {
            string mensaje;
            bool error;

            int[] Opciones = { 1, 2, 3, 4 };

            // Validar que no esté vacía
            if (string.IsNullOrWhiteSpace(opcion))
            {
                IO.MostrarMensaje("INGRESE UNA OPCIÓN VÁLIDA", true);
                return false;
            }

            // Intentar convertir a número
            if (!int.TryParse(opcion, out int numero))
            {
                IO.MostrarMensaje("DEBE INGRESAR UN NÚMERO VÁLIDO", true);
                return false;
            }

            // Validar si el número está dentro de las opciones
            if (Opciones.Contains(numero))
            {
                return true;
            }

            mensaje = "INGRESE UNA OPCIÓN VÁLIDA";
            error = true;
            IO.MostrarMensaje(mensaje, error);
            return false;
        }

        //● Un método auxiliar para pausar la ejecución de forma consistente donde sea necesario
        public static void Pausar()
        {
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey(true);
        }
    }
}
